using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the singleton <see cref="StoreSettings"/> row.
/// </summary>
public sealed class StoreSettingsConfiguration : IEntityTypeConfiguration<StoreSettings>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<StoreSettings> builder)
    {
        builder.Property(s => s.TaxRate).HasPrecision(5, 4);
        builder.Property(s => s.UsdToDopRate).HasPrecision(18, 4);
        builder.Property(s => s.RowVersion).IsRowVersion();
    }
}
