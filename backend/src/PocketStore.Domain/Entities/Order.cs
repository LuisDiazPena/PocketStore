using PocketStore.Domain.Common;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Entities;

/// <summary>
/// A customer purchase, split into one <see cref="VendorOrder"/> per vendor. Aggregate root: every status
/// change goes through it so the derived status and payment status stay consistent.
/// </summary>
public sealed class Order : Entity
{
    /// <summary>Maximum idempotency key length.</summary>
    public const int IdempotencyKeyMaxLength = 64;

    /// <summary>Length of an order number (<c>PS-YYYYMMDD-XXXXXX</c>).</summary>
    public const int OrderNumberLength = 18;

    private readonly List<VendorOrder> _vendorOrders = [];

    private Order()
    {
        OrderNumber = IdempotencyKey = string.Empty;
        ShippingAddress = null!;
    }

    /// <summary>Gets the unique human-readable number.</summary>
    public string OrderNumber { get; private set; }

    /// <summary>Gets the purchasing user id.</summary>
    public Guid CustomerId { get; private set; }

    /// <summary>Gets the status derived from the sub-orders.</summary>
    public OrderStatus Status { get; private set; }

    /// <summary>Gets the payment method.</summary>
    public PaymentMethod PaymentMethod { get; private set; }

    /// <summary>Gets the payment status.</summary>
    public PaymentStatus PaymentStatus { get; private set; }

    /// <summary>Gets the last 4 card digits (card payments only).</summary>
    public string? CardLast4 { get; private set; }

    /// <summary>Gets the card brand (card payments only).</summary>
    public string? CardBrand { get; private set; }

    /// <summary>Gets the delivery address snapshot.</summary>
    public ShippingAddress ShippingAddress { get; private set; }

    /// <summary>Gets the applied coupon code, if any.</summary>
    public string? CouponCode { get; private set; }

    /// <summary>Gets the sum of vendor subtotals.</summary>
    public decimal Subtotal { get; private set; }

    /// <summary>Gets the total discount.</summary>
    public decimal DiscountTotal { get; private set; }

    /// <summary>Gets the total shipping.</summary>
    public decimal ShippingTotal { get; private set; }

    /// <summary>Gets the total tax.</summary>
    public decimal TaxTotal { get; private set; }

    /// <summary>Gets the amount charged, in DOP.</summary>
    public decimal GrandTotal { get; private set; }

    /// <summary>Gets the tax rate in effect at purchase.</summary>
    public decimal TaxRateSnapshot { get; private set; }

    /// <summary>Gets the exchange rate in effect at purchase.</summary>
    public decimal UsdToDopRateSnapshot { get; private set; }

    /// <summary>Gets the currency the customer viewed prices in.</summary>
    public DisplayCurrency DisplayCurrency { get; private set; }

    /// <summary>Gets the client idempotency key (unique per customer).</summary>
    public string IdempotencyKey { get; private set; }

    /// <summary>Gets the vendor sub-orders.</summary>
    public IReadOnlyCollection<VendorOrder> VendorOrders => _vendorOrders.AsReadOnly();

    /// <summary>Creates a pending order from a server-computed quote.</summary>
    /// <param name="placement">Header data.</param>
    /// <param name="quote">Price breakdown from <see cref="OrderPricingCalculator"/>.</param>
    /// <param name="snapshots">Catalog snapshot per variant id, for every quoted line.</param>
    /// <param name="utcNow">Current UTC instant, recorded in the status history.</param>
    /// <returns>The order with every sub-order in <see cref="VendorOrderStatus.Pending"/>.</returns>
    /// <exception cref="DomainValidationException">Missing data or a line without a snapshot.</exception>
    public static Order Place(
        OrderPlacement placement,
        PriceQuote quote,
        IReadOnlyDictionary<Guid, OrderItemSnapshot> snapshots,
        DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(placement);
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(snapshots);
        if (quote.Vendors.Count == 0)
        {
            throw new DomainValidationException("An order needs at least one vendor order.");
        }

        var order = new Order
        {
            OrderNumber = Guard.Required(placement.OrderNumber, nameof(OrderNumber), OrderNumberLength),
            CustomerId = Guard.NotEmpty(placement.CustomerId, nameof(CustomerId)),
            IdempotencyKey = Guard.Required(placement.IdempotencyKey, nameof(IdempotencyKey), IdempotencyKeyMaxLength),
            PaymentMethod = placement.PaymentMethod,
            PaymentStatus = PaymentStatus.Pending,
            ShippingAddress = placement.ShippingAddress ?? throw new DomainValidationException("A shipping address is required."),
            CouponCode = placement.CouponCode is null ? null : Coupon.NormalizeCode(placement.CouponCode),
            Subtotal = quote.Subtotal,
            DiscountTotal = quote.DiscountTotal,
            ShippingTotal = quote.ShippingTotal,
            TaxTotal = quote.TaxTotal,
            GrandTotal = quote.GrandTotal,
            TaxRateSnapshot = placement.TaxRate,
            UsdToDopRateSnapshot = placement.UsdToDopRate,
            DisplayCurrency = placement.DisplayCurrency,
        };

        foreach (var vendorQuote in quote.Vendors)
        {
            order._vendorOrders.Add(VendorOrder.Create(order.Id, vendorQuote, snapshots, order.CustomerId, utcNow));
        }

        order.RefreshStatus();
        return order;
    }

    /// <summary>Records an approved mock card payment: payment becomes Paid and every sub-order moves to Paid.</summary>
    /// <param name="last4">Last 4 card digits.</param>
    /// <param name="brand">Card brand.</param>
    /// <param name="utcNow">Current UTC instant.</param>
    /// <exception cref="DomainException">The order is not an unpaid card order.</exception>
    public void ConfirmCardPayment(string last4, string brand, DateTime utcNow)
    {
        if (PaymentMethod != PaymentMethod.MockCard || PaymentStatus != PaymentStatus.Pending)
        {
            throw new DomainException("Only unpaid card orders can be confirmed.");
        }

        CardLast4 = last4.Length == 4 && last4.All(char.IsAsciiDigit)
            ? last4
            : throw new DomainValidationException("CardLast4 must be 4 digits.");
        CardBrand = Guard.Required(brand, nameof(CardBrand), 20);
        PaymentStatus = PaymentStatus.Paid;
        foreach (var vendorOrder in _vendorOrders)
        {
            vendorOrder.ChangeStatus(VendorOrderStatus.Paid, StatusActor.System, CustomerId, PaymentMethod, utcNow, null);
        }

        RefreshStatus();
    }

    /// <summary>Changes the status of one sub-order and recomputes the order status and payment status.</summary>
    /// <param name="vendorOrderId">Sub-order id.</param>
    /// <param name="target">Requested status.</param>
    /// <param name="actor">Who requests the change (ownership is checked by the application).</param>
    /// <param name="changedByUserId">User performing the change.</param>
    /// <param name="utcNow">Current UTC instant.</param>
    /// <param name="note">Optional note for the history.</param>
    /// <returns>Units to return to stock (non-empty only on cancellation).</returns>
    /// <exception cref="DomainException">The sub-order does not belong to this order.</exception>
    /// <exception cref="InvalidStatusTransitionException">The transition is not allowed for the actor.</exception>
    public IReadOnlyList<StockRelease> ChangeVendorOrderStatus(
        Guid vendorOrderId,
        VendorOrderStatus target,
        StatusActor actor,
        Guid changedByUserId,
        DateTime utcNow,
        string? note = null)
    {
        var vendorOrder = _vendorOrders.FirstOrDefault(v => v.Id == vendorOrderId)
            ?? throw new DomainException("Vendor order not found in this order.");
        var releases = vendorOrder.ChangeStatus(target, actor, changedByUserId, PaymentMethod, utcNow, note);
        RefreshPaymentStatus();
        RefreshStatus();
        return releases;
    }

    private void RefreshPaymentStatus()
    {
        var statuses = _vendorOrders.Select(v => v.Status).ToList();
        if (PaymentStatus == PaymentStatus.Paid && statuses.All(s => s == VendorOrderStatus.Cancelled))
        {
            PaymentStatus = PaymentStatus.Refunded;
            return;
        }

        var live = statuses.Where(s => s != VendorOrderStatus.Cancelled).ToList();
        if (PaymentMethod == PaymentMethod.CashOnDelivery
            && PaymentStatus == PaymentStatus.Pending
            && live.Count > 0
            && live.All(s => s == VendorOrderStatus.Delivered))
        {
            PaymentStatus = PaymentStatus.Paid;
        }
    }

    private void RefreshStatus() => Status = OrderStatusPolicy.Derive(_vendorOrders.Select(v => v.Status).ToList());
}
