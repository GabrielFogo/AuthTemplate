namespace AuthTemplate.Application.Features.Authentication.ForgotPassword;

public sealed record ForgotPasswordResponse(string Email, string? ResetToken);
