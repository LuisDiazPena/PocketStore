using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;
using PocketStore.Domain.ValueObjects;
using PocketStore.Infrastructure.Identity;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Order"/> with its owned shipping address snapshot.
/// </summary>
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.OrderNumber).HasMaxLength(Order.OrderNumberLength).IsUnicode(false);
        builder.Property(o => o.IdempotencyKey).HasMaxLength(Order.IdempotencyKeyMaxLength).IsUnicode(false);
        builder.Property(o => o.CardLast4).HasMaxLength(4).IsUnicode(false).IsFixedLength();
        builder.Property(o => o.CardBrand).HasMaxLength(20);
        builder.Property(o => o.CouponCode).HasMaxLength(Coupon.CodeMaxLength).IsUnicode(false);
        builder.Property(o => o.TaxRateSnapshot).HasPrecision(5, 4);
        builder.Property(o => o.UsdToDopRateSnapshot).HasPrecision(18, 4);

        builder.OwnsOne(o => o.ShippingAddress, address =>
        {
            address.Property(a => a.FullName).HasColumnName("ShipFullName").HasMaxLength(ShippingAddress.ShortMaxLength);
            address.Property(a => a.Phone).HasColumnName("ShipPhone").HasMaxLength(ShippingAddress.ShortMaxLength);
            address.Property(a => a.Line1).HasColumnName("ShipLine1").HasMaxLength(ShippingAddress.LineMaxLength);
            address.Property(a => a.Line2).HasColumnName("ShipLine2").HasMaxLength(ShippingAddress.LineMaxLength);
            address.Property(a => a.City).HasColumnName("ShipCity").HasMaxLength(ShippingAddress.ShortMaxLength);
            address.Property(a => a.Province).HasColumnName("ShipProvince").HasMaxLength(ShippingAddress.ShortMaxLength);
            address.Property(a => a.PostalCode).HasColumnName("ShipPostalCode").HasMaxLength(ShippingAddress.PostalCodeMaxLength);
            address.Property(a => a.Country).HasColumnName("ShipCountry").HasMaxLength(2).IsFixedLength();
        });
        builder.Navigation(o => o.ShippingAddress).IsRequired();

        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(o => o.VendorOrders).WithOne().HasForeignKey(v => v.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(o => o.VendorOrders).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(o => o.OrderNumber).IsUnique();
        builder.HasIndex(o => new { o.CustomerId, o.IdempotencyKey }).IsUnique();
        builder.HasIndex(o => new { o.Status, o.CreatedAt });
    }
}
