using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.Domain.Enums;
using PocketStore.Infrastructure;
using PocketStore.Infrastructure.Persistence;

namespace PocketStore.IntegrationTests.Application;

/// <summary>A migrated, seeded database plus the real application services, one DI scope per operation (like one HTTP request).</summary>
internal sealed class TestApp : IAsyncDisposable
{
    public const string DemoCustomerEmail = "customer@example.com";
    public const string ValidCard = "4242 4242 4242 4242";
    public const string DeclinedCard = "4000 0000 0000 0002";

    private TestApp(ServiceProvider services) => Services = services;

    public ServiceProvider Services { get; }

    public static async Task<TestApp> StartAsync(SqlServerFixture sql, CancellationToken cancellationToken, Action<IServiceCollection>? configure = null)
    {
        var services = TestServices.Build(sql.CreateDatabaseConnectionString(), configure: configure);
        await services.InitializeDatabaseAsync(cancellationToken);
        return new TestApp(services);
    }

    public async Task<T> RunAsync<T>(Func<IServiceProvider, Task<T>> work)
    {
        await using var scope = Services.CreateAsyncScope();
        return await work(scope.ServiceProvider);
    }

    public async Task RunAsync(Func<IServiceProvider, Task> work)
    {
        await using var scope = Services.CreateAsyncScope();
        await work(scope.ServiceProvider);
    }

    public Task<T> DbAsync<T>(Func<PocketStoreDbContext, Task<T>> query) =>
        RunAsync(sp => query(sp.GetRequiredService<PocketStoreDbContext>()));

    public Task<Guid> UserIdAsync(string email) =>
        DbAsync(db => db.Users.Where(u => u.Email == email).Select(u => u.Id).SingleAsync());

    public Task<Guid> DefaultAddressIdAsync(Guid userId) =>
        DbAsync(db => db.Addresses.Where(a => a.UserId == userId && a.IsDefault).Select(a => a.Id).SingleAsync());

    public Task<int> StockAsync(Guid variantId) =>
        DbAsync(db => db.ProductVariants.Where(v => v.Id == variantId).Select(v => v.Stock).SingleAsync());

    /// <summary>Active, in-stock variants of active products from approved vendors.</summary>
    public Task<List<(Guid VariantId, Guid VendorId, Guid ProductId)>> PurchasableVariantsAsync() =>
        DbAsync(async db => (await (
                from v in db.ProductVariants
                join p in db.Products on v.ProductId equals p.Id
                join vendor in db.Vendors on p.VendorId equals vendor.Id
                where v.IsActive && v.Stock >= 5 && p.IsActive && vendor.Status == VendorStatus.Approved
                orderby v.Sku
                select new { v.Id, p.VendorId, ProductId = p.Id })
            .ToListAsync())
            .Select(r => (r.Id, r.VendorId, r.ProductId))
            .ToList());

    /// <summary>Registers a customer with a default address and returns their ids.</summary>
    public async Task<(Guid UserId, Guid AddressId)> RegisterCustomerAsync(string email, CancellationToken cancellationToken)
    {
        var auth = await RunAsync(sp => sp.GetRequiredService<AuthService>()
            .RegisterAsync(new RegisterRequest(email, TestServices.DemoPassword, "Test", "Customer"), "127.0.0.1", cancellationToken));
        var address = await RunAsync(sp => sp.GetRequiredService<AccountService>().CreateAddressAsync(
            auth.User.Id,
            new AddressRequest("Test Customer", "809-555-0100", "Calle 1 #2", null, "Santo Domingo", "Distrito Nacional", "10101", "DO", true),
            cancellationToken));
        return (auth.User.Id, address.Id);
    }

    public Task AddToCartAsync(Guid userId, Guid variantId, int quantity, CancellationToken cancellationToken) =>
        RunAsync(sp => sp.GetRequiredService<CartService>().AddItemAsync(userId, new AddCartItemRequest(variantId, quantity), cancellationToken));

    public Task<OrderDetailDto> PlaceOrderAsync(
        Guid userId,
        Guid addressId,
        string key,
        CancellationToken cancellationToken,
        string? couponCode = null,
        string card = ValidCard) =>
        RunAsync(sp => sp.GetRequiredService<CheckoutService>().PlaceOrderAsync(
            userId,
            key,
            new PlaceOrderRequest(
                addressId,
                couponCode,
                DisplayCurrency.DOP,
                PaymentMethod.MockCard,
                new CardDetails(card, 12, DateTime.UtcNow.Year + 2, "123", "Test Customer")),
            cancellationToken));

    public static string NewKey() => Guid.NewGuid().ToString("N");

    public ValueTask DisposeAsync() => Services.DisposeAsync();
}
