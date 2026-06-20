using AuthTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthTemplate.Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(refreshToken => refreshToken.Id);

        builder.Property(refreshToken => refreshToken.Token)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(refreshToken => refreshToken.Token)
            .IsUnique();

        builder.Property(refreshToken => refreshToken.CreatedByIp)
            .HasMaxLength(64);

        builder.Property(refreshToken => refreshToken.RevokedByIp)
            .HasMaxLength(64);

        builder.Property(refreshToken => refreshToken.ReplacedByToken)
            .HasMaxLength(200);

        builder.Ignore(refreshToken => refreshToken.IsRevoked);
        builder.Ignore(refreshToken => refreshToken.DomainEvents);
    }
}
