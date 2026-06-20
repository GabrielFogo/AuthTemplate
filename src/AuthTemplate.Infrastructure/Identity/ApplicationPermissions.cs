namespace AuthTemplate.Infrastructure.Identity;

public static class ApplicationPermissions
{
    public const string UsersRead = "Users.Read";
    public const string UsersCreate = "Users.Create";
    public const string UsersUpdate = "Users.Update";
    public const string UsersDelete = "Users.Delete";

    public const string RolesRead = "Roles.Read";
    public const string RolesCreate = "Roles.Create";
    public const string RolesUpdate = "Roles.Update";
    public const string RolesManagePermissions = "Roles.ManagePermissions";

    public const string PermissionsRead = "Permissions.Read";
    public const string PermissionsCreate = "Permissions.Create";

    public static IReadOnlyList<PermissionDefinition> All { get; } = new[]
    {
        new PermissionDefinition(UsersRead, "Read users.", "Users"),
        new PermissionDefinition(UsersCreate, "Create users.", "Users"),
        new PermissionDefinition(UsersUpdate, "Update users.", "Users"),
        new PermissionDefinition(UsersDelete, "Delete users.", "Users"),
        new PermissionDefinition(RolesRead, "Read roles.", "Roles"),
        new PermissionDefinition(RolesCreate, "Create roles.", "Roles"),
        new PermissionDefinition(RolesUpdate, "Update roles.", "Roles"),
        new PermissionDefinition(RolesManagePermissions, "Assign permissions to roles.", "Roles"),
        new PermissionDefinition(PermissionsRead, "Read permissions.", "Permissions"),
        new PermissionDefinition(PermissionsCreate, "Create permissions.", "Permissions")
    };
}

public sealed record PermissionDefinition(string Name, string Description, string Group);
