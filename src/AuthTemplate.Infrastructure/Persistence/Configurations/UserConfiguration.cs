using AuthTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthTemplate.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Property(user => user.FirstName)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(user => user.LastName)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(user => user.IsActive)
            .HasDefaultValue(true);

        builder.HasMany(user => user.RefreshTokens)
            .WithOne(refreshToken => refreshToken.User!)
            .HasForeignKey(refreshToken => refreshToken.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(user => user.UserPermissions)
            .WithOne(userPermission => userPermission.User!)
            .HasForeignKey(userPermission => userPermission.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(user => user.DomainEvents);
        builder.Ignore(user => user.FullName);
    }
}
