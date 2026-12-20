using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Coupon"/>.
/// </summary>
public sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        // Guards the atomic "UsedCount + 1" increment at checkout against overshooting the limit.
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Coupons_UsedCount",
            "[UsedCount] >= 0 AND ([UsageLimit] IS NULL OR [UsedCount] <= [UsageLimit])"));

        builder.Property(c => c.Code).HasMaxLength(Coupon.CodeMaxLength).IsUnicode(false);
        builder.HasIndex(c => c.Code).IsUnique();
    }
}
