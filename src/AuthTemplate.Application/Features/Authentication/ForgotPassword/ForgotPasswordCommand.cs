using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Authentication.ForgotPassword;

public sealed record ForgotPasswordCommand(string Email) : ICommand<ForgotPasswordResponse>;
