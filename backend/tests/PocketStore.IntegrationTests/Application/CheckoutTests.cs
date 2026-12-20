using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.Domain.Enums;

namespace PocketStore.IntegrationTests.Application;

public sealed class CheckoutTests(SqlServerFixture sql)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task PlaceOrder_HappyPath_TotalsEqualSumOfVendorOrdersAndStockIsTaken()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var customerId = await app.UserIdAsync(TestApp.DemoCustomerEmail);
        var addressId = await app.DefaultAddressIdAsync(customerId);
        var variants = await app.PurchasableVariantsAsync();
        var first = variants.First();
        var second = variants.First(v => v.VendorId != first.VendorId);
        var stockBefore = (await app.StockAsync(first.VariantId), await app.StockAsync(second.VariantId));
        await app.AddToCartAsync(customerId, first.VariantId, 2, Ct);
        await app.AddToCartAsync(customerId, second.VariantId, 1, Ct);

        var order = await app.PlaceOrderAsync(customerId, addressId, TestApp.NewKey(), Ct, couponCode: "bienvenido10");

        Assert.Equal(2, order.VendorOrders.Count);
        Assert.Equal(order.VendorOrders.Sum(v => v.Amounts.Subtotal), order.Amounts.Subtotal);
        Assert.Equal(order.VendorOrders.Sum(v => v.Amounts.Discount), order.Amounts.Discount);
        Assert.Equal(order.VendorOrders.Sum(v => v.Amounts.Shipping), order.Amounts.Shipping);
        Assert.Equal(order.VendorOrders.Sum(v => v.Amounts.Tax), order.Amounts.Tax);
        Assert.Equal(order.VendorOrders.Sum(v => v.Amounts.Total), order.Amounts.Total);
        Assert.True(order.Amounts.Discount > 0);
        Assert.Equal("BIENVENIDO10", order.CouponCode);
        Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
        Assert.Equal("4242", order.CardLast4);
        Assert.All(order.VendorOrders, v => Assert.Equal(VendorOrderStatus.Paid, v.Status));
        Assert.Equal(stockBefore.Item1 - 2, await app.StockAsync(first.VariantId));
        Assert.Equal(stockBefore.Item2 - 1, await app.StockAsync(second.VariantId));

        var cart = await app.RunAsync(sp => sp.GetRequiredService<CartService>().GetAsync(customerId, Ct));
        Assert.Empty(cart.Items);
        var coupon = await app.DbAsync(db => db.Coupons.SingleAsync(c => c.Code == "BIENVENIDO10", Ct));
        Assert.Equal(1, coupon.UsedCount);
        Assert.Equal(1, await app.DbAsync(db => db.CouponRedemptions.CountAsync(Ct)));
    }

    [Fact]
    public async Task PlaceOrder_TwoParallelCheckoutsForLastUnit_ExactlyOneSucceedsAndOtherConflicts()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var variantId = (await app.PurchasableVariantsAsync()).First().VariantId;
        var alice = await app.RegisterCustomerAsync("alice@example.com", Ct);
        var bob = await app.RegisterCustomerAsync("bob@example.com", Ct);
        await app.AddToCartAsync(alice.UserId, variantId, 1, Ct);
        await app.AddToCartAsync(bob.UserId, variantId, 1, Ct);
        await app.DbAsync(db => db.ProductVariants.Where(v => v.Id == variantId)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Stock, 1), Ct));

        var attempts = await Task.WhenAll(
            Capture(() => app.PlaceOrderAsync(alice.UserId, alice.AddressId, TestApp.NewKey(), Ct)),
            Capture(() => app.PlaceOrderAsync(bob.UserId, bob.AddressId, TestApp.NewKey(), Ct)));

        Assert.Single(attempts, a => a.Error is null);
        Assert.Single(attempts, a => a.Error is ConflictException);
        Assert.Equal(0, await app.StockAsync(variantId));
        Assert.Equal(1, await app.DbAsync(db => db.Orders.CountAsync(Ct)));
    }

    [Fact]
    public async Task PlaceOrder_CouponExhaustedMidCheckout_RollsBackEverything()
    {
        var interceptor = new CouponExhaustingInterceptor { CouponCode = "LASTONE" };
        await using var app = await TestApp.StartAsync(sql, Ct, s => s.AddSingleton<IInterceptor>(interceptor));
        await app.RunAsync(sp => sp.GetRequiredService<CouponService>().CreateAsync(
            new CouponRequest("LASTONE", CouponType.Percentage, 15, null, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(30), 1, true), Ct));
        var customer = await app.RegisterCustomerAsync("carol@example.com", Ct);
        var variantId = (await app.PurchasableVariantsAsync()).First().VariantId;
        await app.AddToCartAsync(customer.UserId, variantId, 2, Ct);
        var stockBefore = await app.StockAsync(variantId);

        interceptor.Arm();
        var conflict = await Assert.ThrowsAsync<ConflictException>(() =>
            app.PlaceOrderAsync(customer.UserId, customer.AddressId, TestApp.NewKey(), Ct, couponCode: "LASTONE"));

        Assert.Contains("LASTONE", conflict.Message, StringComparison.Ordinal);
        Assert.Equal(1, await app.DbAsync(db => db.Coupons.Where(c => c.Code == "LASTONE").Select(c => c.UsedCount).SingleAsync(Ct)));
        Assert.Equal(stockBefore, await app.StockAsync(variantId));
        Assert.Equal(0, await app.DbAsync(db => db.Orders.CountAsync(Ct)));
        Assert.Equal(0, await app.DbAsync(db => db.CouponRedemptions.CountAsync(Ct)));
        var cart = await app.RunAsync(sp => sp.GetRequiredService<CartService>().GetAsync(customer.UserId, Ct));
        Assert.Equal(2, Assert.Single(cart.Items).Quantity);
    }

    [Fact]
    public async Task PlaceOrder_RepeatedIdempotencyKey_ReturnsSameOrderAndTakesStockOnce()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var customer = await app.RegisterCustomerAsync("dave@example.com", Ct);
        var variantId = (await app.PurchasableVariantsAsync()).First().VariantId;
        await app.AddToCartAsync(customer.UserId, variantId, 1, Ct);
        var stockBefore = await app.StockAsync(variantId);
        var key = TestApp.NewKey();

        var first = await app.PlaceOrderAsync(customer.UserId, customer.AddressId, key, Ct);
        var second = await app.PlaceOrderAsync(customer.UserId, customer.AddressId, key, Ct);

        Assert.Equal(first.Id, second.Id);
        Assert.Equal(first.OrderNumber, second.OrderNumber);
        Assert.Equal(stockBefore - 1, await app.StockAsync(variantId));
        Assert.Equal(1, await app.DbAsync(db => db.Orders.CountAsync(Ct)));
    }

    [Fact]
    public async Task PlaceOrder_DeclinedCard_RollsBackAndKeepsCart()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var customer = await app.RegisterCustomerAsync("erin@example.com", Ct);
        var variantId = (await app.PurchasableVariantsAsync()).First().VariantId;
        await app.AddToCartAsync(customer.UserId, variantId, 1, Ct);
        var stockBefore = await app.StockAsync(variantId);

        await Assert.ThrowsAsync<PaymentDeclinedException>(() =>
            app.PlaceOrderAsync(customer.UserId, customer.AddressId, TestApp.NewKey(), Ct, couponCode: "BIENVENIDO10", card: TestApp.DeclinedCard));

        Assert.Equal(stockBefore, await app.StockAsync(variantId));
        Assert.Equal(0, await app.DbAsync(db => db.Orders.CountAsync(Ct)));
        Assert.Equal(0, await app.DbAsync(db => db.Coupons.Where(c => c.Code == "BIENVENIDO10").Select(c => c.UsedCount).SingleAsync(Ct)));
        var cart = await app.RunAsync(sp => sp.GetRequiredService<CartService>().GetAsync(customer.UserId, Ct));
        Assert.Single(cart.Items);
    }

    private static async Task<(OrderDetailDto? Order, Exception? Error)> Capture(Func<Task<OrderDetailDto>> attempt)
    {
        try
        {
            return (await attempt(), null);
        }
        catch (Exception ex)
        {
            return (null, ex);
        }
    }
}
