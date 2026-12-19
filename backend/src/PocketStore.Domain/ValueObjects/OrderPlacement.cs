using PocketStore.Domain.Enums;

namespace PocketStore.Domain.ValueObjects;

/// <summary>Header data for a new order, gathered by the checkout service.</summary>
/// <param name="OrderNumber">Human-readable order number (<c>PS-YYYYMMDD-XXXXXX</c>).</param>
/// <param name="CustomerId">The purchasing user.</param>
/// <param name="IdempotencyKey">Client-provided key that makes checkout retries safe.</param>
/// <param name="PaymentMethod">Selected payment method.</param>
/// <param name="ShippingAddress">Delivery address snapshot.</param>
/// <param name="CouponCode">Applied coupon code, if any.</param>
/// <param name="TaxRate">Tax rate in effect.</param>
/// <param name="UsdToDopRate">Exchange rate in effect.</param>
/// <param name="DisplayCurrency">Currency the customer viewed prices in.</param>
public sealed record OrderPlacement(
    string OrderNumber,
    Guid CustomerId,
    string IdempotencyKey,
    PaymentMethod PaymentMethod,
    ShippingAddress ShippingAddress,
    string? CouponCode,
    decimal TaxRate,
    decimal UsdToDopRate,
    DisplayCurrency DisplayCurrency);
