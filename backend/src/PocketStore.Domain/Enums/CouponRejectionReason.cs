namespace PocketStore.Domain.Enums;

/// <summary>Why a coupon cannot be applied to an order.</summary>
public enum CouponRejectionReason
{
    /// <summary>The coupon was deactivated by an admin.</summary>
    Inactive = 0,

    /// <summary>The validity window has not started.</summary>
    NotStarted = 1,

    /// <summary>The validity window has ended.</summary>
    Expired = 2,

    /// <summary>The usage limit has been reached.</summary>
    UsageLimitReached = 3,

    /// <summary>The order subtotal is below the coupon minimum.</summary>
    MinimumNotMet = 4,
}
