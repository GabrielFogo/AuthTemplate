using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;

namespace AuthTemplate.Application.Features.Roles.CreateRole;

public sealed record CreateRoleCommand(string Name, string? Description) : ICommand<RoleDto>;
