using PocketStore.Domain.Enums;

namespace PocketStore.Application.DTOs;

/// <summary>Quote request (§8).</summary>
/// <param name="AddressId">One of the caller's addresses.</param>
/// <param name="CouponCode">Optional coupon code.</param>
/// <param name="Currency">Display currency.</param>
public sealed record QuoteRequest(Guid AddressId, string? CouponCode, DisplayCurrency Currency);

/// <summary>Order placement request; the <c>Idempotency-Key</c> header travels separately.</summary>
/// <param name="AddressId">One of the caller's addresses.</param>
/// <param name="CouponCode">Optional coupon code.</param>
/// <param name="Currency">Display currency.</param>
/// <param name="PaymentMethod">Mock card or cash on delivery.</param>
/// <param name="Card">Card data, required for <see cref="PaymentMethod.MockCard"/>. Never stored.</param>
public sealed record PlaceOrderRequest(
    Guid AddressId,
    string? CouponCode,
    DisplayCurrency Currency,
    PaymentMethod PaymentMethod,
    CardDetails? Card);

/// <summary>Mock card data. Only the last 4 digits and the brand are ever persisted.</summary>
/// <param name="Number">Card number (12–19 digits, Luhn).</param>
/// <param name="ExpiryMonth">Expiry month 1–12.</param>
/// <param name="ExpiryYear">Four-digit expiry year.</param>
/// <param name="Cvv">3–4 digit security code.</param>
/// <param name="HolderName">Name on the card.</param>
public sealed record CardDetails(string Number, int ExpiryMonth, int ExpiryYear, string Cvv, string HolderName)
{
    /// <summary>Hides the card data so logs and debuggers never show it.</summary>
    /// <returns>A redacted description.</returns>
    public override string ToString() => "CardDetails { *** }";
}

/// <summary>Monetary breakdown of a quote, order or vendor order.</summary>
/// <param name="Subtotal">Sum of lines.</param>
/// <param name="Discount">Discount.</param>
/// <param name="Shipping">Shipping.</param>
/// <param name="Tax">Tax.</param>
/// <param name="Total">Grand total.</param>
public sealed record AmountsDto(decimal Subtotal, decimal Discount, decimal Shipping, decimal Tax, decimal Total);

/// <summary>A priced line in a quote.</summary>
/// <param name="VariantId">Variant id.</param>
/// <param name="ProductName">Product name.</param>
/// <param name="VariantLabel">Variant label.</param>
/// <param name="ImageUrl">Image URL.</param>
/// <param name="UnitPrice">Unit price (DOP).</param>
/// <param name="Quantity">Units.</param>
/// <param name="LineTotal">Line total (DOP).</param>
public sealed record QuoteLineDto(
    Guid VariantId,
    string ProductName,
    string VariantLabel,
    string? ImageUrl,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

/// <summary>The part of a quote fulfilled by one vendor.</summary>
/// <param name="VendorId">Vendor id.</param>
/// <param name="VendorName">Store name.</param>
/// <param name="Lines">Lines.</param>
/// <param name="Amounts">Amounts in DOP.</param>
public sealed record VendorQuoteDto(Guid VendorId, string VendorName, IReadOnlyList<QuoteLineDto> Lines, AmountsDto Amounts);

/// <summary>Server-computed checkout breakdown; the only authoritative amounts.</summary>
/// <param name="Vendors">Per-vendor breakdown.</param>
/// <param name="Amounts">Order amounts in DOP.</param>
/// <param name="DisplayAmounts">Order amounts in <paramref name="Currency"/>.</param>
/// <param name="Currency">Display currency.</param>
/// <param name="UsdToDopRate">Rate used for USD display.</param>
/// <param name="TaxRate">Tax rate applied.</param>
/// <param name="CouponCode">Applied coupon, if any.</param>
public sealed record QuoteDto(
    IReadOnlyList<VendorQuoteDto> Vendors,
    AmountsDto Amounts,
    AmountsDto DisplayAmounts,
    DisplayCurrency Currency,
    decimal UsdToDopRate,
    decimal TaxRate,
    string? CouponCode);
