using AuthTemplate.Application.Common.Cqrs;

namespace AuthTemplate.Application.Features.Roles.AssignPermissionToRole;

public sealed record AssignPermissionToRoleCommand(Guid RoleId, string PermissionName) : ICommand;
