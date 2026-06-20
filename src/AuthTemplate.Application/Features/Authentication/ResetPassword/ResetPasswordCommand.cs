using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Authentication.ResetPassword;

public sealed record ResetPasswordCommand(string Email, string Token, string NewPassword) : ICommand;
