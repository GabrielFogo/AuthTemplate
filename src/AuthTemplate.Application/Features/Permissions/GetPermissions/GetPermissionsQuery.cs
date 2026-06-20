using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Common.Dtos;

namespace AuthTemplate.Application.Features.Permissions.GetPermissions;

public sealed record GetPermissionsQuery : IQuery<IReadOnlyList<PermissionDto>>;
