using AuthTemplate.Domain.Common;

namespace AuthTemplate.Domain.Entities;

public sealed class Permission : Entity, IAuditableEntity
{
    private readonly List<RolePermission> _rolePermissions = new();
    private readonly List<UserPermission> _userPermissions = new();

    private Permission()
    {
    }

    public Permission(string name, string? description, string? group)
        : base(Guid.NewGuid())
    {
        Name = name;
        Description = description;
        Group = group;
    }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public string? Group { get; private set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public IReadOnlyCollection<RolePermission> RolePermissions => _rolePermissions.AsReadOnly();

    public IReadOnlyCollection<UserPermission> UserPermissions => _userPermissions.AsReadOnly();

    public void Update(string? description, string? group)
    {
        Description = description;
        Group = group;
    }
}
