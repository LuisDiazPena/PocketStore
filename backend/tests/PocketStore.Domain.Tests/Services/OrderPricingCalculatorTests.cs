using PocketStore.Domain.Common;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;

namespace PocketStore.Domain.Tests.Services;

public class OrderPricingCalculatorTests
{
    private static readonly PricingSettings Settings = new(0.18m, 250.00m, 3000.00m);
    private static readonly Guid VendorA = Guid.NewGuid();
    private static readonly Guid VendorB = Guid.NewGuid();
    private static readonly Guid VendorC = Guid.NewGuid();

    [Fact]
    public void Single_vendor_below_threshold_pays_shipping_and_tax()
    {
        var quote = OrderPricingCalculator.Calculate([Line(VendorA, 1000m, 2)], Settings, null);

        var vendor = Assert.Single(quote.Vendors);
        Assert.Equal(2000m, vendor.Subtotal);
        Assert.Equal(250m, vendor.Shipping);
        Assert.Equal(360m, vendor.Tax);
        Assert.Equal(2610m, vendor.Total);
        Assert.Equal(2610m, quote.GrandTotal);
    }

    [Fact]
    public void Vendor_subtotal_equal_to_threshold_ships_free()
    {
        var quote = OrderPricingCalculator.Calculate([Line(VendorA, 1500m, 2)], Settings, null);

        Assert.Equal(0m, quote.ShippingTotal);
        Assert.Equal(540m, quote.TaxTotal);
        Assert.Equal(3540m, quote.GrandTotal);
    }

    [Fact]
    public void Percentage_discount_is_allocated_proportionally_and_tax_uses_discounted_subtotal()
    {
        var quote = OrderPricingCalculator.Calculate(
            [Line(VendorA, 1000m, 2), Line(VendorB, 500m, 2)],
            Settings,
            new Discount(CouponType.Percentage, 10m));

        Assert.Equal(3000m, quote.Subtotal);
        Assert.Equal(300m, quote.DiscountTotal);
        var a = quote.Vendors.Single(v => v.VendorId == VendorA);
        var b = quote.Vendors.Single(v => v.VendorId == VendorB);
        Assert.Equal(200m, a.DiscountAllocated);
        Assert.Equal(100m, b.DiscountAllocated);
        Assert.Equal(324m, a.Tax);
        Assert.Equal(162m, b.Tax);
        Assert.Equal(2374m, a.Total);
        Assert.Equal(1312m, b.Total);
        Assert.Equal(500m, quote.ShippingTotal);
        Assert.Equal(3686m, quote.GrandTotal);
    }

    [Fact]
    public void Free_shipping_threshold_uses_subtotal_before_discount()
    {
        var quote = OrderPricingCalculator.Calculate(
            [Line(VendorA, 3000m, 1)],
            Settings,
            new Discount(CouponType.Percentage, 50m));

        Assert.Equal(0m, quote.ShippingTotal);
        Assert.Equal(1500m, quote.DiscountTotal);
    }

    [Fact]
    public void Rounding_remainder_goes_to_the_vendor_with_the_largest_subtotal()
    {
        var quote = OrderPricingCalculator.Calculate(
            [Line(VendorA, 100m, 1), Line(VendorB, 100m, 1), Line(VendorC, 100.03m, 1)],
            Settings,
            new Discount(CouponType.FixedAmount, 10m));

        Assert.Equal(3.33m, quote.Vendors.Single(v => v.VendorId == VendorA).DiscountAllocated);
        Assert.Equal(3.33m, quote.Vendors.Single(v => v.VendorId == VendorB).DiscountAllocated);
        Assert.Equal(3.34m, quote.Vendors.Single(v => v.VendorId == VendorC).DiscountAllocated);
        Assert.Equal(10m, quote.DiscountTotal);
    }

    [Fact]
    public void Fixed_discount_is_capped_at_subtotal()
    {
        var quote = OrderPricingCalculator.Calculate([Line(VendorA, 500m, 1)], Settings, new Discount(CouponType.FixedAmount, 800m));

        Assert.Equal(500m, quote.DiscountTotal);
        Assert.Equal(0m, quote.TaxTotal);
        Assert.Equal(250m, quote.GrandTotal);
    }

    [Fact]
    public void Order_amounts_equal_the_sum_of_vendor_amounts()
    {
        var quote = OrderPricingCalculator.Calculate(
            [Line(VendorA, 333.33m, 3), Line(VendorB, 1234.56m, 1), Line(VendorA, 19.99m, 7)],
            Settings,
            new Discount(CouponType.Percentage, 15m));

        Assert.Equal(2, quote.Vendors.Count);
        Assert.Equal(quote.Vendors.Sum(v => v.Subtotal), quote.Subtotal);
        Assert.Equal(quote.Vendors.Sum(v => v.DiscountAllocated), quote.DiscountTotal);
        Assert.Equal(quote.Subtotal - quote.DiscountTotal + quote.ShippingTotal + quote.TaxTotal, quote.GrandTotal);
        Assert.All(quote.Vendors, v => Assert.Equal(v.Subtotal - v.DiscountAllocated + v.Shipping + v.Tax, v.Total));
    }

    [Theory]
    [InlineData(2.345, 2.34)]
    [InlineData(2.355, 2.36)]
    [InlineData(10.125, 10.12)]
    public void Rounding_is_bankers_rounding(decimal value, decimal expected)
    {
        Assert.Equal(expected, Money.Round(value));
    }

    [Fact]
    public void Line_total_is_rounded()
    {
        var quote = OrderPricingCalculator.Calculate([Line(VendorA, 10.125m, 1)], Settings, null);

        Assert.Equal(10.12m, quote.Vendors[0].Lines[0].LineTotal);
    }

    [Theory]
    [InlineData(5900, 59, 100)]
    [InlineData(100, 58.5, 1.71)]
    public void Usd_conversion_divides_by_rate_and_rounds(decimal dop, decimal rate, decimal expected)
    {
        Assert.Equal(expected, OrderPricingCalculator.ToUsd(dop, rate));
    }

    [Fact]
    public void Empty_lines_are_rejected()
    {
        Assert.Throws<DomainValidationException>(() => OrderPricingCalculator.Calculate([], Settings, null));
    }

    [Fact]
    public void Non_positive_quantity_is_rejected()
    {
        Assert.Throws<DomainValidationException>(() => OrderPricingCalculator.Calculate([Line(VendorA, 10m, 0)], Settings, null));
    }

    private static PricingLine Line(Guid vendorId, decimal price, int quantity) => new(vendorId, Guid.NewGuid(), price, quantity);
}
