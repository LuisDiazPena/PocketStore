using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Tests.Entities;

public class OrderTests
{
    private static readonly DateTime Now = new(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc);
    private static readonly Guid CustomerId = Guid.NewGuid();
    private static readonly Guid VendorUserId = Guid.NewGuid();
    private readonly Guid _vendorA = Guid.NewGuid();
    private readonly Guid _vendorB = Guid.NewGuid();
    private readonly Guid _variantA = Guid.NewGuid();
    private readonly Guid _variantB = Guid.NewGuid();

    [Fact]
    public void Placed_order_is_pending_with_one_sub_order_per_vendor()
    {
        var order = CreateOrder(PaymentMethod.CashOnDelivery);

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
        Assert.Equal(2, order.VendorOrders.Count);
        Assert.All(order.VendorOrders, vo =>
        {
            var entry = Assert.Single(vo.StatusHistory);
            Assert.Null(entry.From);
            Assert.Equal(VendorOrderStatus.Pending, entry.To);
        });
        Assert.Equal(order.VendorOrders.Sum(v => v.Total), order.GrandTotal);
        Assert.Equal("BIENVENIDO10", order.CouponCode);
    }

    [Fact]
    public void Card_payment_marks_order_and_every_sub_order_paid()
    {
        var order = CreateOrder(PaymentMethod.MockCard);

        order.ConfirmCardPayment("4242", "Visa", Now);

        Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
        Assert.Equal("4242", order.CardLast4);
        Assert.All(order.VendorOrders, vo => Assert.Equal(VendorOrderStatus.Paid, vo.Status));
        Assert.Equal(OrderStatus.Processing, order.Status);
    }

    [Fact]
    public void Card_payment_on_cash_on_delivery_order_is_rejected()
    {
        var order = CreateOrder(PaymentMethod.CashOnDelivery);

        Assert.Throws<DomainException>(() => order.ConfirmCardPayment("4242", "Visa", Now));
    }

    [Fact]
    public void Cancelling_returns_stock_and_cancelling_everything_refunds_paid_order()
    {
        var order = CreateOrder(PaymentMethod.MockCard);
        order.ConfirmCardPayment("4242", "Visa", Now);
        var a = SubOrder(order, _vendorA);
        var b = SubOrder(order, _vendorB);

        var releases = order.ChangeVendorOrderStatus(a.Id, VendorOrderStatus.Cancelled, StatusActor.Customer, CustomerId, Now);

        Assert.Equal([new StockRelease(_variantA, 2)], releases);
        Assert.Equal(OrderStatus.Processing, order.Status);
        Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);

        order.ChangeVendorOrderStatus(b.Id, VendorOrderStatus.Cancelled, StatusActor.Customer, CustomerId, Now);

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.Refunded, order.PaymentStatus);
    }

    [Fact]
    public void Cash_on_delivery_is_paid_once_all_live_sub_orders_are_delivered()
    {
        var order = CreateOrder(PaymentMethod.CashOnDelivery);
        var a = SubOrder(order, _vendorA);
        var b = SubOrder(order, _vendorB);

        order.ChangeVendorOrderStatus(b.Id, VendorOrderStatus.Cancelled, StatusActor.Admin, VendorUserId, Now);
        foreach (var status in new[] { VendorOrderStatus.Preparing, VendorOrderStatus.Shipped })
        {
            Assert.Empty(order.ChangeVendorOrderStatus(a.Id, status, StatusActor.Vendor, VendorUserId, Now));
            Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
        }

        order.ChangeVendorOrderStatus(a.Id, VendorOrderStatus.Delivered, StatusActor.Vendor, VendorUserId, Now, "Left at door");

        Assert.Equal(OrderStatus.Completed, order.Status);
        Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
        Assert.Equal(4, a.StatusHistory.Count);
        Assert.Equal("Left at door", a.StatusHistory.Last().Note);
    }

    [Fact]
    public void Customer_cannot_cancel_a_sub_order_in_preparation()
    {
        var order = CreateOrder(PaymentMethod.CashOnDelivery);
        var a = SubOrder(order, _vendorA);
        order.ChangeVendorOrderStatus(a.Id, VendorOrderStatus.Preparing, StatusActor.Vendor, VendorUserId, Now);

        Assert.Throws<InvalidStatusTransitionException>(() =>
            order.ChangeVendorOrderStatus(a.Id, VendorOrderStatus.Cancelled, StatusActor.Customer, CustomerId, Now));
        Assert.Equal(VendorOrderStatus.Preparing, a.Status);
    }

    [Fact]
    public void Unpaid_card_order_cannot_be_prepared()
    {
        var order = CreateOrder(PaymentMethod.MockCard);
        var a = SubOrder(order, _vendorA);

        Assert.Throws<InvalidStatusTransitionException>(() =>
            order.ChangeVendorOrderStatus(a.Id, VendorOrderStatus.Preparing, StatusActor.Vendor, VendorUserId, Now));
    }

    [Fact]
    public void Missing_catalog_snapshot_is_rejected()
    {
        var quote = Quote();
        var snapshots = new Dictionary<Guid, OrderItemSnapshot> { [_variantA] = Snapshot("A") };

        Assert.Throws<DomainValidationException>(() => Order.Place(Placement(PaymentMethod.MockCard), quote, snapshots, Now));
    }

    private static VendorOrder SubOrder(Order order, Guid vendorId) => order.VendorOrders.Single(v => v.VendorId == vendorId);

    private static OrderItemSnapshot Snapshot(string name) =>
        new($"Product {name}", "Default", $"SKU-{name}", "https://placehold.co/800x800?text=Product");

    private static OrderPlacement Placement(PaymentMethod method) => new(
        OrderNumberGenerator.Generate(Now),
        CustomerId,
        Guid.NewGuid().ToString("N"),
        method,
        ShippingAddress.Create("Ana Pérez", "809-555-0101", "Calle 1 #2", null, "Santo Domingo", "Distrito Nacional", "10101"),
        "bienvenido10",
        0.18m,
        60m,
        DisplayCurrency.DOP);

    private PriceQuote Quote() => OrderPricingCalculator.Calculate(
        [new PricingLine(_vendorA, _variantA, 1000m, 2), new PricingLine(_vendorB, _variantB, 500m, 1)],
        new PricingSettings(0.18m, 250m, 3000m),
        new Discount(CouponType.Percentage, 10m));

    private Order CreateOrder(PaymentMethod method)
    {
        var snapshots = new Dictionary<Guid, OrderItemSnapshot> { [_variantA] = Snapshot("A"), [_variantB] = Snapshot("B") };
        return Order.Place(Placement(method), Quote(), snapshots, Now);
    }
}
