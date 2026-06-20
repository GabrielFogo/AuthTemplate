using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Application.Features.Authentication.RefreshToken;

public sealed class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, AuthenticationResponse>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly AuthenticationTokenIssuer _tokenIssuer;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IRequestContextService _requestContext;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        AuthenticationTokenIssuer tokenIssuer,
        IDateTimeProvider dateTimeProvider,
        IRequestContextService requestContext)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _tokenIssuer = tokenIssuer;
        _dateTimeProvider = dateTimeProvider;
        _requestContext = requestContext;
    }

    public async Task<AuthenticationResponse> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var existingToken = await _refreshTokenRepository.GetByTokenAsync(command.RefreshToken, cancellationToken);

        if (existingToken is null || !existingToken.IsActive(_dateTimeProvider.UtcNow))
        {
            throw new UnauthorizedException("The refresh token is invalid or no longer active.");
        }

        var user = await _userRepository.GetByIdAsync(existingToken.UserId, cancellationToken);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException("The refresh token is invalid or no longer active.");
        }

        var response = await _tokenIssuer.IssueAsync(user, cancellationToken);

        existingToken.Revoke(_dateTimeProvider.UtcNow, _requestContext.IpAddress, response.RefreshToken);
        _refreshTokenRepository.Update(existingToken);

        return response;
    }
}
