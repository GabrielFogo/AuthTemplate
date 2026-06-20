using AuthTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthTemplate.Infrastructure.Persistence.Configurations;

public sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permissions");

        builder.HasKey(permission => permission.Id);

        builder.Property(permission => permission.Name)
            .IsRequired()
            .HasMaxLength(128);

        builder.HasIndex(permission => permission.Name)
            .IsUnique();

        builder.Property(permission => permission.Description)
            .HasMaxLength(256);

        builder.Property(permission => permission.Group)
            .HasMaxLength(64);

        builder.HasMany(permission => permission.RolePermissions)
            .WithOne(rolePermission => rolePermission.Permission!)
            .HasForeignKey(rolePermission => rolePermission.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(permission => permission.UserPermissions)
            .WithOne(userPermission => userPermission.Permission!)
            .HasForeignKey(userPermission => userPermission.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(permission => permission.DomainEvents);
    }
}
