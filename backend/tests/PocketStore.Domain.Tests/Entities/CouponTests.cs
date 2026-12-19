using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;

namespace PocketStore.Domain.Tests.Entities;

public class CouponTests
{
    private static readonly DateTime Start = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime End = new(2027, 12, 31, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Code_is_normalized_to_upper_case()
    {
        var coupon = Coupon.Create(" bienvenido10 ", CouponType.Percentage, 10m, null, Start, End, 100);

        Assert.Equal("BIENVENIDO10", coupon.Code);
        Assert.True(coupon.IsActive);
    }

    [Theory]
    [InlineData("AB")]
    [InlineData("HAS SPACE")]
    [InlineData("ÑANDU")]
    public void Malformed_codes_are_rejected(string code)
    {
        Assert.Throws<DomainValidationException>(() => Coupon.NormalizeCode(code));
    }

    [Fact]
    public void Valid_coupon_returns_its_discount_rule()
    {
        var coupon = Coupon.Create("SAVE500", CouponType.FixedAmount, 500m, 1000m, Start, End, null);

        var discount = coupon.ToDiscount(1000m, Start);

        Assert.Equal(CouponType.FixedAmount, discount.Type);
        Assert.Equal(500m, discount.Value);
    }

    [Fact]
    public void Validity_window_is_start_inclusive_and_end_exclusive()
    {
        var coupon = Coupon.Create("WINDOW", CouponType.Percentage, 10m, null, Start, End, null);

        Assert.Equal(CouponRejectionReason.NotStarted, coupon.GetRejectionReason(100m, Start.AddTicks(-1)));
        Assert.Null(coupon.GetRejectionReason(100m, Start));
        Assert.Equal(CouponRejectionReason.Expired, coupon.GetRejectionReason(100m, End));
    }

    [Fact]
    public void Inactive_coupon_is_rejected()
    {
        var coupon = Coupon.Create("OFF", CouponType.Percentage, 10m, null, Start, End, null);
        coupon.Deactivate();

        var ex = Assert.Throws<CouponNotApplicableException>(() => coupon.ToDiscount(100m, Start));
        Assert.Equal(CouponRejectionReason.Inactive, ex.Reason);
    }

    [Fact]
    public void Subtotal_below_minimum_is_rejected()
    {
        var coupon = Coupon.Create("MIN", CouponType.Percentage, 10m, 1000m, Start, End, null);

        Assert.Equal(CouponRejectionReason.MinimumNotMet, coupon.GetRejectionReason(999.99m, Start));
        Assert.Null(coupon.GetRejectionReason(1000m, Start));
    }

    [Theory]
    [InlineData(CouponType.Percentage, 0)]
    [InlineData(CouponType.Percentage, 100.01)]
    [InlineData(CouponType.FixedAmount, -1)]
    public void Out_of_range_values_are_rejected(CouponType type, decimal value)
    {
        Assert.Throws<DomainValidationException>(() => Coupon.Create("BAD", type, value, null, Start, End, null));
    }

    [Fact]
    public void Expiry_must_be_after_start()
    {
        Assert.Throws<DomainValidationException>(() => Coupon.Create("BAD", CouponType.Percentage, 5m, null, End, Start, null));
    }
}
