using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PocketStore.Domain.Common;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;
using PocketStore.Infrastructure.Identity;
using PocketStore.Infrastructure.Persistence.Converters;

namespace PocketStore.Infrastructure.Persistence;

/// <summary>
/// EF Core context for the marketplace, including the ASP.NET Core Identity tables.
/// </summary>
/// <param name="options">Context options configured by the composition root.</param>
public sealed class PocketStoreDbContext(DbContextOptions<PocketStoreDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    /// <summary>Gets the address book entries.</summary>
    public DbSet<Address> Addresses => Set<Address>();

    /// <summary>Gets the refresh tokens.</summary>
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    /// <summary>Gets the vendors.</summary>
    public DbSet<Vendor> Vendors => Set<Vendor>();

    /// <summary>Gets the categories.</summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>Gets the products.</summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>Gets the product variants.</summary>
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();

    /// <summary>Gets the carts.</summary>
    public DbSet<Cart> Carts => Set<Cart>();

    /// <summary>Gets the wishlist entries.</summary>
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();

    /// <summary>Gets the coupons.</summary>
    public DbSet<Coupon> Coupons => Set<Coupon>();

    /// <summary>Gets the coupon redemptions.</summary>
    public DbSet<CouponRedemption> CouponRedemptions => Set<CouponRedemption>();

    /// <summary>Gets the store settings (single row).</summary>
    public DbSet<StoreSettings> StoreSettings => Set<StoreSettings>();

    /// <summary>Gets the customer orders.</summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>Gets the per-vendor sub-orders.</summary>
    public DbSet<VendorOrder> VendorOrders => Set<VendorOrder>();

    /// <summary>Gets the order lines.</summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <summary>Gets the product reviews.</summary>
    public DbSet<Review> Reviews => Set<Review>();

    /// <inheritdoc />
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();

        // Enums are stored as text so the database stays readable and reordering members is safe.
        StoreAsString<CouponType>(configurationBuilder);
        StoreAsString<DisplayCurrency>(configurationBuilder);
        StoreAsString<OrderStatus>(configurationBuilder);
        StoreAsString<PaymentMethod>(configurationBuilder);
        StoreAsString<PaymentStatus>(configurationBuilder);
        StoreAsString<ReviewStatus>(configurationBuilder);
        StoreAsString<VendorOrderStatus>(configurationBuilder);
        StoreAsString<VendorStatus>(configurationBuilder);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(PocketStoreDbContext).Assembly);

        builder.Entity<ApplicationUser>(user =>
        {
            user.Property(u => u.FirstName).HasMaxLength(ApplicationUser.NameMaxLength);
            user.Property(u => u.LastName).HasMaxLength(ApplicationUser.NameMaxLength);
        });

        foreach (var entityType in builder.Model.GetEntityTypes()
                     .Where(t => !t.IsOwned() && typeof(Entity).IsAssignableFrom(t.ClrType)))
        {
            // Ids are created by the domain; without this, EF treats a new child with a set key as existing.
            builder.Entity(entityType.ClrType).Property(nameof(Entity.Id)).ValueGeneratedNever();
        }
    }

    private static void StoreAsString<TEnum>(ModelConfigurationBuilder configurationBuilder)
        where TEnum : struct, Enum
    {
        configurationBuilder.Properties<TEnum>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<TEnum?>().HaveConversion<string>().HaveMaxLength(20);
    }
}
