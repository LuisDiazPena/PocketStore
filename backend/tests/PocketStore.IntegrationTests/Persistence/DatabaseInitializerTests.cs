using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.Security;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;
using PocketStore.Domain.ValueObjects;
using PocketStore.Infrastructure;
using PocketStore.Infrastructure.Identity;
using PocketStore.Infrastructure.Persistence;

namespace PocketStore.IntegrationTests.Persistence;

public sealed class DatabaseInitializerTests(SqlServerFixture sql)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public void Model_HasNoChangesMissingFromMigrations()
    {
        using var services = TestServices.Build(sql.CreateDatabaseConnectionString());
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PocketStoreDbContext>();

        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task InitializeTwice_AppliesMigrationsAndSeedsWithoutDuplicates()
    {
        await using var services = TestServices.Build(sql.CreateDatabaseConnectionString());

        await services.InitializeDatabaseAsync(Ct);
        var first = await CountAsync(services);
        await services.InitializeDatabaseAsync(Ct);
        var second = await CountAsync(services);

        Assert.Equal(first, second);
        Assert.Equal(new SeedCounts(Users: 4, Roles: 3, Categories: 12, Vendors: 2, Products: 13, Variants: 31, Images: 15,
            Coupons: 1, Settings: 1, Addresses: 1), second);
    }

    [Fact]
    public async Task Initialize_SeedsExpectedReferenceAndDemoData()
    {
        await using var services = TestServices.Build(sql.CreateDatabaseConnectionString());
        await services.InitializeDatabaseAsync(Ct);

        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PocketStoreDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        Assert.Empty(await db.Database.GetPendingMigrationsAsync(Ct));

        var admin = await users.FindByEmailAsync(TestServices.AdminEmail);
        Assert.NotNull(admin);
        Assert.True(await users.IsInRoleAsync(admin, RoleNames.Admin));

        var coupon = await db.Coupons.SingleAsync(Ct);
        Assert.Equal("BIENVENIDO10", coupon.Code);
        Assert.Equal(CouponType.Percentage, coupon.Type);
        Assert.Equal(10m, coupon.Value);
        Assert.Equal(100, coupon.UsageLimit);
        Assert.Null(coupon.GetRejectionReason(1000m, new DateTime(2027, 12, 31, 23, 0, 0, DateTimeKind.Utc)));
        Assert.Equal(CouponRejectionReason.Expired, coupon.GetRejectionReason(1000m, new DateTime(2028, 1, 1, 0, 0, 0, DateTimeKind.Utc)));

        var settings = await db.StoreSettings.SingleAsync(Ct);
        Assert.Equal(StoreSettings.SingletonId, settings.Id);
        Assert.Equal(0.18m, settings.TaxRate);
        Assert.Equal(250.00m, settings.ShippingFeePerVendor);
        Assert.Equal(3000.00m, settings.FreeShippingThreshold);
        Assert.NotEmpty(settings.RowVersion);

        Assert.Equal(3, await db.Categories.CountAsync(c => c.ParentId == null, Ct));
        Assert.All(await db.Vendors.ToListAsync(Ct), v => Assert.Equal(VendorStatus.Approved, v.Status));

        var products = await db.Products.Include(p => p.Variants).Include(p => p.Images).ToListAsync(Ct);
        Assert.All(products, p =>
        {
            Assert.InRange(p.Variants.Count, 1, 4);
            Assert.Single(p.Images, i => i.IsMain);
            Assert.All(p.Images, i => Assert.StartsWith("https://images.unsplash.com/", i.Url, StringComparison.Ordinal));
            Assert.Equal(0m, p.AverageRating);
            Assert.Equal(DateTimeKind.Utc, p.CreatedAt.Kind);
            Assert.NotEqual(default, p.CreatedAt);
            Assert.Equal(p.CreatedAt, p.UpdatedAt);
        });
    }

    [Fact]
    public async Task Initialize_WithoutAdminOrDemoConfig_SeedsReferenceDataOnly()
    {
        await using var services = TestServices.Build(sql.CreateDatabaseConnectionString(), withAdminAndDemo: false);
        await services.InitializeDatabaseAsync(Ct);

        var counts = await CountAsync(services);

        Assert.Equal(new SeedCounts(Users: 0, Roles: 3, Categories: 12, Vendors: 0, Products: 0, Variants: 0, Images: 0,
            Coupons: 1, Settings: 1, Addresses: 0), counts);
    }

    [Fact]
    public async Task SecondDefaultAddress_IsRejectedByFilteredUniqueIndex()
    {
        await using var services = TestServices.Build(sql.CreateDatabaseConnectionString());
        await services.InitializeDatabaseAsync(Ct);

        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PocketStoreDbContext>();
        var existing = await db.Addresses.SingleAsync(Ct);
        var details = ShippingAddress.Create("Ana Pérez", "809-555-0199", "Calle El Conde 5", null, "Santo Domingo", "Distrito Nacional", null);

        db.Addresses.Add(Address.Create(existing.UserId, details, isDefault: false));
        await db.SaveChangesAsync(Ct);
        db.Addresses.Add(Address.Create(existing.UserId, details, isDefault: true));

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync(Ct));
    }

    [Fact]
    public async Task UpdatingAnEntity_RefreshesUpdatedAtAndKeepsCreatedAt()
    {
        await using var services = TestServices.Build(sql.CreateDatabaseConnectionString());
        await services.InitializeDatabaseAsync(Ct);

        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PocketStoreDbContext>();
        var variant = await db.ProductVariants.FirstAsync(Ct);
        var createdAt = variant.CreatedAt;
        var rowVersion = variant.RowVersion;

        variant.SetStock(variant.Stock + 1);
        await db.SaveChangesAsync(Ct);

        Assert.Equal(createdAt, variant.CreatedAt);
        Assert.True(variant.UpdatedAt >= createdAt);
        Assert.NotEqual(rowVersion, variant.RowVersion);
    }

    private static async Task<SeedCounts> CountAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PocketStoreDbContext>();
        return new SeedCounts(
            await db.Users.CountAsync(Ct),
            await db.Roles.CountAsync(Ct),
            await db.Categories.CountAsync(Ct),
            await db.Vendors.CountAsync(Ct),
            await db.Products.CountAsync(Ct),
            await db.ProductVariants.CountAsync(Ct),
            await db.Set<ProductImage>().CountAsync(Ct),
            await db.Coupons.CountAsync(Ct),
            await db.StoreSettings.CountAsync(Ct),
            await db.Addresses.CountAsync(Ct));
    }

    private sealed record SeedCounts(
        int Users,
        int Roles,
        int Categories,
        int Vendors,
        int Products,
        int Variants,
        int Images,
        int Coupons,
        int Settings,
        int Addresses);
}
