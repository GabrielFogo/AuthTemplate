namespace AuthTemplate.Application.Common.Models;

public sealed record RefreshTokenResult(string Token, DateTime ExpiresAtUtc);
