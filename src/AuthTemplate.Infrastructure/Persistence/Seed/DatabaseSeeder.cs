using AuthTemplate.Application.Common.Interfaces;
using AuthTemplate.Domain.Entities;
using AuthTemplate.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AuthTemplate.Infrastructure.Persistence.Seed;

public sealed class DatabaseSeeder
{
    public const string AdministratorRole = "Administrator";

    private readonly AppDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IConfiguration _configuration;

    public DatabaseSeeder(
        AppDbContext context,
        UserManager<User> userManager,
        RoleManager<Role> roleManager,
        IDateTimeProvider dateTimeProvider,
        IConfiguration configuration)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _dateTimeProvider = dateTimeProvider;
        _configuration = configuration;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedPermissionsAsync(cancellationToken);
        await SeedAdministratorRoleAsync(cancellationToken);
        await SeedAdministratorUserAsync();
    }

    private async Task SeedPermissionsAsync(CancellationToken cancellationToken)
    {
        var existingNames = await _context.Permissions
            .Select(permission => permission.Name)
            .ToListAsync(cancellationToken);

        var missing = ApplicationPermissions.All
            .Where(definition => !existingNames.Contains(definition.Name))
            .Select(definition => new Permission(definition.Name, definition.Description, definition.Group)
            {
                CreatedAtUtc = _dateTimeProvider.UtcNow
            })
            .ToList();

        if (missing.Count != 0)
        {
            await _context.Permissions.AddRangeAsync(missing, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SeedAdministratorRoleAsync(CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByNameAsync(AdministratorRole);

        if (role is null)
        {
            role = new Role(AdministratorRole, "Full administrative access.");
            await _roleManager.CreateAsync(role);
        }

        var permissionIds = await _context.Permissions
            .Select(permission => permission.Id)
            .ToListAsync(cancellationToken);

        var assignedPermissionIds = await _context.RolePermissions
            .Where(rolePermission => rolePermission.RoleId == role.Id)
            .Select(rolePermission => rolePermission.PermissionId)
            .ToListAsync(cancellationToken);

        var missingPermissionIds = permissionIds.Except(assignedPermissionIds).ToList();

        if (missingPermissionIds.Count != 0)
        {
            var rolePermissions = missingPermissionIds
                .Select(permissionId => new RolePermission(role.Id, permissionId));

            await _context.RolePermissions.AddRangeAsync(rolePermissions, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SeedAdministratorUserAsync()
    {
        var email = _configuration["Seed:AdminEmail"] ?? "admin@authtemplate.local";
        var userName = _configuration["Seed:AdminUserName"] ?? "administrator";
        var password = _configuration["Seed:AdminPassword"] ?? "Admin#12345";

        var existing = await _userManager.FindByEmailAsync(email);

        if (existing is not null)
        {
            return;
        }

        var user = new User
        {
            Email = email,
            UserName = userName,
            FirstName = "System",
            LastName = "Administrator",
            EmailConfirmed = true,
            IsActive = true,
            CreatedAtUtc = _dateTimeProvider.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, password);

        if (createResult.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, AdministratorRole);
        }
    }
}
