using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Interfaces;

namespace AuthTemplate.Application.Features.Authentication.Logout;

public sealed class LogoutCommandHandler : ICommandHandler<LogoutCommand, Unit>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IRequestContextService _requestContext;

    public LogoutCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IDateTimeProvider dateTimeProvider,
        IRequestContextService requestContext)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _dateTimeProvider = dateTimeProvider;
        _requestContext = requestContext;
    }

    public async Task<Unit> Handle(LogoutCommand command, CancellationToken cancellationToken)
    {
        var token = await _refreshTokenRepository.GetByTokenAsync(command.RefreshToken, cancellationToken);

        if (token is not null && token.IsActive(_dateTimeProvider.UtcNow))
        {
            token.Revoke(_dateTimeProvider.UtcNow, _requestContext.IpAddress);
            _refreshTokenRepository.Update(token);
        }

        return Unit.Value;
    }
}
