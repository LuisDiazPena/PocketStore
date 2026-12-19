using PocketStore.Domain.Enums;

namespace PocketStore.Domain.Exceptions;

/// <summary>Raised when a coupon cannot be applied to an order.</summary>
public sealed class CouponNotApplicableException : DomainException
{
    /// <summary>Initializes a new instance with the rejection reason.</summary>
    /// <param name="code">The coupon code.</param>
    /// <param name="reason">Why the coupon was rejected.</param>
    public CouponNotApplicableException(string code, CouponRejectionReason reason)
        : base($"Coupon {code} cannot be applied: {reason}.")
    {
        Code = code;
        Reason = reason;
    }

    /// <summary>Gets the coupon code.</summary>
    public string Code { get; }

    /// <summary>Gets why the coupon was rejected.</summary>
    public CouponRejectionReason Reason { get; }
}
