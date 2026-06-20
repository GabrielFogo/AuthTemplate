using AuthTemplate.Application.Common.Dtos;
using AuthTemplate.Domain.Entities;

namespace AuthTemplate.Application.Common.Mappings;

public static class MappingExtensions
{
    public static UserDto ToDto(this User user, IReadOnlyList<string> roles)
    {
        return new UserDto(
            user.Id,
            user.Email ?? string.Empty,
            user.UserName ?? string.Empty,
            user.FirstName,
            user.LastName,
            user.IsActive,
            user.EmailConfirmed,
            user.CreatedAtUtc,
            roles);
    }

    public static RoleDto ToDto(this Role role)
    {
        var permissions = role.RolePermissions
            .Where(rolePermission => rolePermission.Permission is not null)
            .Select(rolePermission => rolePermission.Permission!.Name)
            .OrderBy(name => name)
            .ToList();

        return new RoleDto(role.Id, role.Name ?? string.Empty, role.Description, permissions);
    }

    public static PermissionDto ToDto(this Permission permission)
    {
        return new PermissionDto(
            permission.Id,
            permission.Name,
            permission.Description,
            permission.Group,
            permission.CreatedAtUtc);
    }
}
