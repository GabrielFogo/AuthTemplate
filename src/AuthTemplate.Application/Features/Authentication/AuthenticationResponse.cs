namespace AuthTemplate.Application.Features.Authentication;

public sealed record AuthenticationResponse(
    Guid UserId,
    string Email,
    string UserName,
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    string TokenType,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);
