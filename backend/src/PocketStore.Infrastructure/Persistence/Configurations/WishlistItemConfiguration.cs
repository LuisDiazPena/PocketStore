using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;
using PocketStore.Infrastructure.Identity;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WishlistItem"/>.
/// </summary>
public sealed class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WishlistItem> builder)
    {
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Product>().WithMany().HasForeignKey(w => w.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();
        builder.HasIndex(w => w.ProductId);
    }
}
