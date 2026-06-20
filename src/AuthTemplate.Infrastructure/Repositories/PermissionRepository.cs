using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Domain.Entities;
using AuthTemplate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuthTemplate.Infrastructure.Repositories;

public sealed class PermissionRepository : IPermissionRepository
{
    private readonly AppDbContext _context;

    public PermissionRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.Permissions.FirstOrDefaultAsync(permission => permission.Id == id, cancellationToken);
    }

    public Task<Permission?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return _context.Permissions.FirstOrDefaultAsync(permission => permission.Name == name, cancellationToken);
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return _context.Permissions.AnyAsync(permission => permission.Name == name, cancellationToken);
    }

    public async Task<IReadOnlyList<Permission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Permissions
            .OrderBy(permission => permission.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Permission permission, CancellationToken cancellationToken = default)
    {
        await _context.Permissions.AddAsync(permission, cancellationToken);
    }

    public async Task AddUserPermissionAsync(UserPermission userPermission, CancellationToken cancellationToken = default)
    {
        await _context.UserPermissions.AddAsync(userPermission, cancellationToken);
    }

    public Task<bool> UserHasDirectPermissionAsync(Guid userId, Guid permissionId, CancellationToken cancellationToken = default)
    {
        return _context.UserPermissions.AnyAsync(
            userPermission => userPermission.UserId == userId && userPermission.PermissionId == permissionId,
            cancellationToken);
    }

    public async Task<bool> UserHasPermissionAsync(Guid userId, string permissionName, CancellationToken cancellationToken = default)
    {
        var hasDirectPermission = await (
            from userPermission in _context.UserPermissions
            join permission in _context.Permissions on userPermission.PermissionId equals permission.Id
            where userPermission.UserId == userId && permission.Name == permissionName
            select userPermission.UserId).AnyAsync(cancellationToken);

        if (hasDirectPermission)
        {
            return true;
        }

        return await (
            from userRole in _context.UserRoles
            join rolePermission in _context.RolePermissions on userRole.RoleId equals rolePermission.RoleId
            join permission in _context.Permissions on rolePermission.PermissionId equals permission.Id
            where userRole.UserId == userId && permission.Name == permissionName
            select userRole.UserId).AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetUserPermissionNamesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var directPermissions =
            from userPermission in _context.UserPermissions
            join permission in _context.Permissions on userPermission.PermissionId equals permission.Id
            where userPermission.UserId == userId
            select permission.Name;

        var rolePermissions =
            from userRole in _context.UserRoles
            join rolePermission in _context.RolePermissions on userRole.RoleId equals rolePermission.RoleId
            join permission in _context.Permissions on rolePermission.PermissionId equals permission.Id
            where userRole.UserId == userId
            select permission.Name;

        return await directPermissions
            .Union(rolePermissions)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
