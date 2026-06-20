using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Authentication.Register;

public sealed record RegisterCommand(
    string Email,
    string UserName,
    string Password,
    string FirstName,
    string LastName) : ICommand<AuthenticationResponse>;
