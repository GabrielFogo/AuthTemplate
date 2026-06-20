using Microsoft.AspNetCore.Identity;

namespace AuthTemplate.Domain.Entities;

public sealed class Role : IdentityRole<Guid>
{
    private readonly List<RolePermission> _rolePermissions = new();

    public Role()
    {
        Id = Guid.NewGuid();
    }

    public Role(string name, string? description)
        : this()
    {
        Name = name;
        NormalizedName = name.ToUpperInvariant();
        Description = description;
    }

    public string? Description { get; set; }

    public IReadOnlyCollection<RolePermission> RolePermissions => _rolePermissions.AsReadOnly();
}
