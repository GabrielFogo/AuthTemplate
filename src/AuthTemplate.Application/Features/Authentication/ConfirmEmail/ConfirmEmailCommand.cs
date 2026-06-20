using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Authentication.ConfirmEmail;

public sealed record ConfirmEmailCommand(Guid UserId, string Token) : ICommand;
