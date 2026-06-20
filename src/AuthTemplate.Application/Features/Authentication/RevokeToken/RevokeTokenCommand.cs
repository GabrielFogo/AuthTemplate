using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Authentication.RevokeToken;

public sealed record RevokeTokenCommand(string RefreshToken) : ICommand;
