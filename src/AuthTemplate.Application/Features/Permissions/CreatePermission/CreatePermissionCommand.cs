using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;

namespace AuthTemplate.Application.Features.Permissions.CreatePermission;

public sealed record CreatePermissionCommand(string Name, string? Description, string? Group)
    : ICommand<PermissionDto>;
