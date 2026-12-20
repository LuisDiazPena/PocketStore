using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ProductImage"/>.
/// </summary>
public sealed class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("ProductImages");
        builder.Property(i => i.Url).HasMaxLength(ProductImage.UrlMaxLength);
        builder.Property(i => i.AltText).HasMaxLength(ProductImage.AltTextMaxLength);
        builder.HasIndex(i => new { i.ProductId, i.SortOrder });
    }
}
