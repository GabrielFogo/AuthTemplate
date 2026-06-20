namespace AuthTemplate.Integration;

public sealed record ApiSuccess<T>(bool Success, T Data);

public sealed record AuthResult(
    Guid UserId,
    string Email,
    string UserName,
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    string TokenType,
    string[] Roles,
    string[] Permissions);

public sealed record RegisterRequest(
    string Email,
    string UserName,
    string Password,
    string FirstName,
    string LastName);

public sealed record LoginRequest(string Email, string Password);

public sealed record RefreshRequest(string RefreshToken);
