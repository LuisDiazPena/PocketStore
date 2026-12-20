using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;
using PocketStore.Infrastructure.Identity;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VendorOrderStatusChange"/>.
/// </summary>
public sealed class VendorOrderStatusChangeConfiguration : IEntityTypeConfiguration<VendorOrderStatusChange>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<VendorOrderStatusChange> builder)
    {
        builder.ToTable("VendorOrderStatusChanges");
        builder.Property(c => c.Note).HasMaxLength(VendorOrder.NoteMaxLength);
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(c => c.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => new { c.VendorOrderId, c.At });
        builder.HasIndex(c => c.ChangedByUserId);
    }
}
