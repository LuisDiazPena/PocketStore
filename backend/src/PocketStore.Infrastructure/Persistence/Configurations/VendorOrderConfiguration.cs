using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VendorOrder"/> with its items and status timeline.
/// </summary>
public sealed class VendorOrderConfiguration : IEntityTypeConfiguration<VendorOrder>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<VendorOrder> builder)
    {
        builder.HasOne<Vendor>().WithMany().HasForeignKey(v => v.VendorId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(v => v.Items).WithOne().HasForeignKey(i => i.VendorOrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(v => v.StatusHistory).WithOne().HasForeignKey(c => c.VendorOrderId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(v => v.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(v => v.StatusHistory).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(v => new { v.OrderId, v.VendorId }).IsUnique();
        builder.HasIndex(v => new { v.VendorId, v.Status });
    }
}
