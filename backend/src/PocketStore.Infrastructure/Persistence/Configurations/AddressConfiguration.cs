using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;
using PocketStore.Domain.ValueObjects;
using PocketStore.Infrastructure.Identity;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Address"/>.
/// </summary>
public sealed class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.Property(a => a.FullName).HasMaxLength(ShippingAddress.ShortMaxLength);
        builder.Property(a => a.Phone).HasMaxLength(ShippingAddress.ShortMaxLength);
        builder.Property(a => a.Line1).HasMaxLength(ShippingAddress.LineMaxLength);
        builder.Property(a => a.Line2).HasMaxLength(ShippingAddress.LineMaxLength);
        builder.Property(a => a.City).HasMaxLength(ShippingAddress.ShortMaxLength);
        builder.Property(a => a.Province).HasMaxLength(ShippingAddress.ShortMaxLength);
        builder.Property(a => a.PostalCode).HasMaxLength(ShippingAddress.PostalCodeMaxLength);
        builder.Property(a => a.Country).HasMaxLength(2).IsFixedLength().HasDefaultValue(ShippingAddress.DefaultCountry);

        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(a => a.UserId, "IX_Addresses_UserId");

        // The database guarantees at most one default address per user, even under concurrent requests.
        builder.HasIndex(a => a.UserId, "UX_Addresses_UserId_Default").IsUnique().HasFilter("[IsDefault] = 1");
    }
}
