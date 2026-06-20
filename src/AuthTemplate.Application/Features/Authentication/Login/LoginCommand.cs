using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Authentication.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<AuthenticationResponse>;
