using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;

namespace PocketStore.IntegrationTests.Application;

public sealed class OrderLifecycleTests(SqlServerFixture sql)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task VendorShipsAndDelivers_OrderCompletes_AndOtherVendorCannotTouchIt()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var customer = await app.RegisterCustomerAsync("frank@example.com", Ct);
        var variant = (await app.PurchasableVariantsAsync()).First();
        var otherVendor = (await app.PurchasableVariantsAsync()).First(v => v.VendorId != variant.VendorId).VendorId;
        await app.AddToCartAsync(customer.UserId, variant.VariantId, 1, Ct);
        var order = await app.PlaceOrderAsync(customer.UserId, customer.AddressId, TestApp.NewKey(), Ct);
        var vendorOrderId = Assert.Single(order.VendorOrders).Id;
        var vendorUserId = await app.DbAsync(db => Task.FromResult(db.Vendors.Single(v => v.Id == variant.VendorId).UserId));

        await Assert.ThrowsAsync<NotFoundException>(() => ChangeAsync(app, otherVendor, vendorUserId, vendorOrderId, VendorOrderStatus.Preparing));
        await Assert.ThrowsAsync<InvalidStatusTransitionException>(() => ChangeAsync(app, variant.VendorId, vendorUserId, vendorOrderId, VendorOrderStatus.Delivered));
        foreach (var status in new[] { VendorOrderStatus.Preparing, VendorOrderStatus.Shipped, VendorOrderStatus.Delivered })
        {
            await ChangeAsync(app, variant.VendorId, vendorUserId, vendorOrderId, status);
        }

        var final = await app.RunAsync(sp => sp.GetRequiredService<OrderService>().GetMineAsync(customer.UserId, order.Id, Ct));
        Assert.Equal(OrderStatus.Completed, final.Status);
        Assert.Equal(
            [null, VendorOrderStatus.Pending, VendorOrderStatus.Paid, VendorOrderStatus.Preparing, VendorOrderStatus.Shipped],
            Assert.Single(final.VendorOrders).History.Select(h => h.From).ToArray());
    }

    [Fact]
    public async Task CustomerCancelsPaidVendorOrder_StockIsRestoredAndPaymentRefunded()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var customer = await app.RegisterCustomerAsync("grace@example.com", Ct);
        var intruder = await app.RegisterCustomerAsync("mallory@example.com", Ct);
        var variantId = (await app.PurchasableVariantsAsync()).First().VariantId;
        var stockBefore = await app.StockAsync(variantId);
        await app.AddToCartAsync(customer.UserId, variantId, 3, Ct);
        var order = await app.PlaceOrderAsync(customer.UserId, customer.AddressId, TestApp.NewKey(), Ct);
        var vendorOrderId = Assert.Single(order.VendorOrders).Id;

        await Assert.ThrowsAsync<NotFoundException>(() => app.RunAsync(sp =>
            sp.GetRequiredService<OrderService>().CancelVendorOrderAsync(intruder.UserId, order.Id, vendorOrderId, Ct)));
        var cancelled = await app.RunAsync(sp =>
            sp.GetRequiredService<OrderService>().CancelVendorOrderAsync(customer.UserId, order.Id, vendorOrderId, Ct));

        Assert.Equal(OrderStatus.Cancelled, cancelled.Status);
        Assert.Equal(PaymentStatus.Refunded, cancelled.PaymentStatus);
        Assert.Equal(stockBefore, await app.StockAsync(variantId));
    }

    private static Task<VendorPanelOrderDto> ChangeAsync(TestApp app, Guid vendorId, Guid userId, Guid vendorOrderId, VendorOrderStatus status) =>
        app.RunAsync(sp => sp.GetRequiredService<VendorOrderService>()
            .ChangeStatusAsync(vendorId, userId, vendorOrderId, new ChangeVendorOrderStatusRequest(status, null), Ct));
}
