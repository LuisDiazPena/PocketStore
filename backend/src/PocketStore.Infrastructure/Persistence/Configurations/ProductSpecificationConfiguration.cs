using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ProductSpecification"/>.
/// </summary>
public sealed class ProductSpecificationConfiguration : IEntityTypeConfiguration<ProductSpecification>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ProductSpecification> builder)
    {
        builder.ToTable("ProductSpecifications");
        builder.Property(s => s.Key).HasMaxLength(ProductSpecification.KeyMaxLength);
        builder.Property(s => s.Value).HasMaxLength(ProductSpecification.ValueMaxLength);
        builder.HasIndex(s => new { s.ProductId, s.Key }).IsUnique();
    }
}
