using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Exceptions;
using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Application.Features.Authentication.RevokeToken;

public sealed class RevokeTokenCommandHandler : ICommandHandler<RevokeTokenCommand, Unit>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IRequestContextService _requestContext;

    public RevokeTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IDateTimeProvider dateTimeProvider,
        IRequestContextService requestContext)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _dateTimeProvider = dateTimeProvider;
        _requestContext = requestContext;
    }

    public async Task<Unit> Handle(RevokeTokenCommand command, CancellationToken cancellationToken)
    {
        var token = await _refreshTokenRepository.GetByTokenAsync(command.RefreshToken, cancellationToken)
            ?? throw new NotFoundException("The refresh token was not found.");

        if (!token.IsActive(_dateTimeProvider.UtcNow))
        {
            throw new BadRequestException("The refresh token is already inactive.");
        }

        token.Revoke(_dateTimeProvider.UtcNow, _requestContext.IpAddress);
        _refreshTokenRepository.Update(token);

        return Unit.Value;
    }
}
