using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;

namespace AuthTemplate.Application.Features.Roles.GetRoles;

public sealed record GetRolesQuery : IQuery<IReadOnlyList<RoleDto>>;
