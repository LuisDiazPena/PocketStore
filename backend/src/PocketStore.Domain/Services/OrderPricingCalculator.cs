using PocketStore.Domain.Common;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;

namespace PocketStore.Domain.Services;

/// <summary>
/// Pure implementation of the pricing rules (SPEC §5). The server always recomputes with it and never trusts client amounts.
/// </summary>
public static class OrderPricingCalculator
{
    /// <summary>Prices a set of lines.</summary>
    /// <param name="lines">Lines to price; at least one.</param>
    /// <param name="settings">Store pricing parameters.</param>
    /// <param name="discount">Optional coupon discount; validity must be checked by the caller.</param>
    /// <returns>The full breakdown.</returns>
    /// <exception cref="DomainValidationException">No lines, or a line with a non-positive quantity or negative price.</exception>
    public static PriceQuote Calculate(IReadOnlyCollection<PricingLine> lines, PricingSettings settings, Discount? discount)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(settings);
        if (lines.Count == 0)
        {
            throw new DomainValidationException("At least one line is required to price an order.");
        }

        var groups = lines
            .Select(Validate)
            .GroupBy(l => l.VendorId)
            .Select(g => (VendorId: g.Key, Lines: g.Select(PriceLine).ToList()))
            .Select(g => (g.VendorId, g.Lines, Subtotal: g.Lines.Sum(l => l.LineTotal)))
            .ToList();

        var subtotal = groups.Sum(g => g.Subtotal);
        var discountTotal = CalculateDiscount(subtotal, discount);
        var allocations = Allocate(discountTotal, groups.Select(g => g.Subtotal).ToList());

        var vendors = groups
            .Select((g, i) =>
            {
                var allocated = allocations[i];
                var shipping = g.Subtotal >= settings.FreeShippingThreshold ? 0m : settings.ShippingFeePerVendor;
                var tax = Money.Round((g.Subtotal - allocated) * settings.TaxRate);
                return new VendorPriceQuote(g.VendorId, g.Lines, g.Subtotal, allocated, shipping, tax, g.Subtotal - allocated + shipping + tax);
            })
            .ToList();

        return new PriceQuote(
            vendors,
            subtotal,
            vendors.Sum(v => v.DiscountAllocated),
            vendors.Sum(v => v.Shipping),
            vendors.Sum(v => v.Tax),
            vendors.Sum(v => v.Total));
    }

    /// <summary>Converts a DOP amount to USD for display.</summary>
    /// <param name="amountDop">Amount in DOP.</param>
    /// <param name="usdToDopRate">DOP per 1 USD; must be positive.</param>
    /// <returns>The rounded USD amount.</returns>
    /// <exception cref="DomainValidationException">The rate is not positive.</exception>
    public static decimal ToUsd(decimal amountDop, decimal usdToDopRate)
    {
        return usdToDopRate <= 0
            ? throw new DomainValidationException("The exchange rate must be greater than zero.")
            : Money.Round(amountDop / usdToDopRate);
    }

    private static PricingLine Validate(PricingLine line)
    {
        if (line.Quantity <= 0)
        {
            throw new DomainValidationException("Quantity must be greater than zero.");
        }

        return line.UnitPrice < 0 ? throw new DomainValidationException("Unit price cannot be negative.") : line;
    }

    private static PricedLine PriceLine(PricingLine line) =>
        new(line.VariantId, line.UnitPrice, line.Quantity, Money.Round(line.UnitPrice * line.Quantity));

    private static decimal CalculateDiscount(decimal subtotal, Discount? discount) => discount switch
    {
        null => 0m,
        { Type: CouponType.Percentage } => Money.Round(subtotal * discount.Value / 100m),
        _ => Math.Min(discount.Value, subtotal),
    };

    private static decimal[] Allocate(decimal discountTotal, IReadOnlyList<decimal> subtotals)
    {
        var shares = new decimal[subtotals.Count];
        var total = subtotals.Sum();
        if (discountTotal == 0 || total == 0)
        {
            return shares;
        }

        var largest = 0;
        for (var i = 0; i < subtotals.Count; i++)
        {
            shares[i] = Money.Round(discountTotal * subtotals[i] / total);
            if (subtotals[i] > subtotals[largest])
            {
                largest = i;
            }
        }

        // Rounding each share can drift by cents; the largest vendor absorbs it so the parts always add up.
        shares[largest] += discountTotal - shares.Sum();
        return shares;
    }
}
