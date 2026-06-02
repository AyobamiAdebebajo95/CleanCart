using CleanCart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanCart.Infrastructure.Persistence.Configurations;

public class RevokedTokenConfiguration : IEntityTypeConfiguration<RevokedToken>
{
    public void Configure(EntityTypeBuilder<RevokedToken> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Jti)
            .IsRequired()
            .HasMaxLength(200);

        // Fast lookup on every authenticated request
        builder.HasIndex(t => t.Jti).IsUnique();

        // Used by the cleanup job
        builder.HasIndex(t => t.ExpiresAt);
    }
}
