using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Authentication.ChangeEmail;

public sealed record ChangeEmailCommand(string NewEmail, string CurrentPassword) : ICommand;
