using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Users.GrantPermissionToUser;

public sealed record GrantPermissionToUserCommand(Guid UserId, string PermissionName) : ICommand;
