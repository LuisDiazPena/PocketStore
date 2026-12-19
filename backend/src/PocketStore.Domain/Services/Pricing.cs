using PocketStore.Domain.Enums;

namespace PocketStore.Domain.Services;

/// <summary>One cart line to be priced.</summary>
/// <param name="VendorId">Vendor selling the variant.</param>
/// <param name="VariantId">The variant.</param>
/// <param name="UnitPrice">Current unit price in DOP.</param>
/// <param name="Quantity">Units purchased.</param>
public sealed record PricingLine(Guid VendorId, Guid VariantId, decimal UnitPrice, int Quantity);

/// <summary>Store-wide pricing parameters.</summary>
/// <param name="TaxRate">Tax rate applied to discounted vendor subtotals (e.g. 0.18).</param>
/// <param name="ShippingFeePerVendor">Flat shipping fee charged per vendor.</param>
/// <param name="FreeShippingThreshold">Vendor subtotal (before discount) from which shipping is free.</param>
public sealed record PricingSettings(decimal TaxRate, decimal ShippingFeePerVendor, decimal FreeShippingThreshold);

/// <summary>Discount rule taken from a coupon.</summary>
/// <param name="Type">Percentage or fixed amount.</param>
/// <param name="Value">Percentage (0–100] or DOP amount.</param>
public sealed record Discount(CouponType Type, decimal Value);

/// <summary>A priced line.</summary>
/// <param name="VariantId">The variant.</param>
/// <param name="UnitPrice">Unit price in DOP.</param>
/// <param name="Quantity">Units purchased.</param>
/// <param name="LineTotal">Rounded unit price × quantity.</param>
public sealed record PricedLine(Guid VariantId, decimal UnitPrice, int Quantity, decimal LineTotal);

/// <summary>Amounts for the part of an order fulfilled by one vendor.</summary>
/// <param name="VendorId">The vendor.</param>
/// <param name="Lines">Priced lines of that vendor.</param>
/// <param name="Subtotal">Sum of line totals.</param>
/// <param name="DiscountAllocated">Share of the order discount.</param>
/// <param name="Shipping">Shipping fee.</param>
/// <param name="Tax">Tax on the discounted subtotal.</param>
/// <param name="Total">Subtotal − discount + shipping + tax.</param>
public sealed record VendorPriceQuote(
    Guid VendorId,
    IReadOnlyList<PricedLine> Lines,
    decimal Subtotal,
    decimal DiscountAllocated,
    decimal Shipping,
    decimal Tax,
    decimal Total);

/// <summary>Full price breakdown of an order, in DOP.</summary>
/// <param name="Vendors">Per-vendor breakdowns, in first-appearance order.</param>
/// <param name="Subtotal">Sum of vendor subtotals.</param>
/// <param name="DiscountTotal">Sum of allocated discounts.</param>
/// <param name="ShippingTotal">Sum of vendor shipping.</param>
/// <param name="TaxTotal">Sum of vendor tax.</param>
/// <param name="GrandTotal">Sum of vendor totals.</param>
public sealed record PriceQuote(
    IReadOnlyList<VendorPriceQuote> Vendors,
    decimal Subtotal,
    decimal DiscountTotal,
    decimal ShippingTotal,
    decimal TaxTotal,
    decimal GrandTotal);
