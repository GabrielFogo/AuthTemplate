using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Authentication.Logout;

public sealed record LogoutCommand(string RefreshToken) : ICommand;
