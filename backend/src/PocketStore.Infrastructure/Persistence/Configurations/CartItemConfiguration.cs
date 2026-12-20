using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CartItem"/>.
/// </summary>
public sealed class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems", t => t.HasCheckConstraint(
            "CK_CartItems_Quantity",
            $"[Quantity] BETWEEN 1 AND {Cart.MaxQuantityPerItem}"));

        builder.HasOne<ProductVariant>().WithMany().HasForeignKey(i => i.VariantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(i => new { i.CartId, i.VariantId }).IsUnique();
        builder.HasIndex(i => i.VariantId);
    }
}
