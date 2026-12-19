namespace PocketStore.Domain.Enums;

/// <summary>How a coupon value is applied to the order subtotal.</summary>
public enum CouponType
{
    /// <summary>Value is a percentage (0–100] of the subtotal.</summary>
    Percentage = 0,

    /// <summary>Value is a fixed DOP amount, capped at the subtotal.</summary>
    FixedAmount = 1,
}
