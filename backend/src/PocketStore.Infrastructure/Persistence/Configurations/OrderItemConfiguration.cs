using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="OrderItem"/>, an immutable catalog snapshot.
/// </summary>
public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    /// <summary>Maximum length of the variant label snapshot.</summary>
    public const int VariantLabelMaxLength = 160;

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(i => i.ProductNameSnapshot).HasMaxLength(Product.NameMaxLength);
        builder.Property(i => i.VariantLabelSnapshot).HasMaxLength(VariantLabelMaxLength);
        builder.Property(i => i.SkuSnapshot).HasMaxLength(ProductVariant.SkuMaxLength).IsUnicode(false);
        builder.Property(i => i.ImageUrlSnapshot).HasMaxLength(ProductImage.UrlMaxLength);

        builder.HasOne<ProductVariant>().WithMany().HasForeignKey(i => i.VariantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(i => i.VariantId);
    }
}
