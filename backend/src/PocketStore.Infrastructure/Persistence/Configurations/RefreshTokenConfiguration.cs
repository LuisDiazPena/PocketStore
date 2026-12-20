using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;
using PocketStore.Infrastructure.Identity;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RefreshToken"/>.
/// </summary>
public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.Property(t => t.TokenHash).HasMaxLength(RefreshToken.HashLength).IsUnicode(false).IsFixedLength();
        builder.Property(t => t.ReplacedByHash).HasMaxLength(RefreshToken.HashLength).IsUnicode(false).IsFixedLength();
        builder.Property(t => t.CreatedByIp).HasMaxLength(RefreshToken.IpMaxLength).IsUnicode(false);

        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(t => t.TokenHash).IsUnique();
        builder.HasIndex(t => t.FamilyId);
        builder.HasIndex(t => t.UserId);
    }
}
