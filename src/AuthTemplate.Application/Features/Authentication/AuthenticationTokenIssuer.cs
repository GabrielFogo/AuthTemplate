using AuthTemplate.Application.Common.Interfaces;
using RefreshTokenEntity = AuthTemplate.Domain.Entities.RefreshToken;
using User = AuthTemplate.Domain.Entities.User;

namespace AuthTemplate.Application.Features.Authentication;

public sealed class AuthenticationTokenIssuer
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IIdentityService _identityService;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IRequestContextService _requestContext;

    public AuthenticationTokenIssuer(
        IJwtTokenService jwtTokenService,
        IIdentityService identityService,
        IPermissionRepository permissionRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IDateTimeProvider dateTimeProvider,
        IRequestContextService requestContext)
    {
        _jwtTokenService = jwtTokenService;
        _identityService = identityService;
        _permissionRepository = permissionRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _dateTimeProvider = dateTimeProvider;
        _requestContext = requestContext;
    }

    public async Task<AuthenticationResponse> IssueAsync(User user, CancellationToken cancellationToken)
    {
        var roles = await _identityService.GetRolesAsync(user, cancellationToken);
        var permissions = await _permissionRepository.GetUserPermissionNamesAsync(user.Id, cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(
            user.Id,
            user.Email ?? string.Empty,
            user.UserName ?? string.Empty,
            roles,
            permissions);

        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshTokenEntity(
            user.Id,
            refreshToken.Token,
            refreshToken.ExpiresAtUtc,
            _dateTimeProvider.UtcNow,
            _requestContext.IpAddress);

        await _refreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);

        return new AuthenticationResponse(
            user.Id,
            user.Email ?? string.Empty,
            user.UserName ?? string.Empty,
            accessToken.Token,
            refreshToken.Token,
            accessToken.ExpiresAtUtc,
            "Bearer",
            roles,
            permissions);
    }
}
