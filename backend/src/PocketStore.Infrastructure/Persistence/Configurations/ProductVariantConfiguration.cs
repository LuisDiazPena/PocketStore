using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ProductVariant"/>, the unit that carries price and stock.
/// </summary>
public sealed class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        // The check constraint is the last line of defense for atomic stock decrements at checkout.
        builder.ToTable(t => t.HasCheckConstraint("CK_ProductVariants_Stock", "[Stock] >= 0"));

        builder.Property(v => v.Sku).HasMaxLength(ProductVariant.SkuMaxLength).IsUnicode(false);
        builder.Property(v => v.Size).HasMaxLength(ProductVariant.OptionMaxLength);
        builder.Property(v => v.Color).HasMaxLength(ProductVariant.OptionMaxLength);
        builder.Property(v => v.Model).HasMaxLength(ProductVariant.OptionMaxLength);
        builder.Property(v => v.RowVersion).IsRowVersion();

        builder.HasIndex(v => v.Sku).IsUnique();
        builder.HasIndex(v => new { v.ProductId, v.IsActive, v.Price });
    }
}
