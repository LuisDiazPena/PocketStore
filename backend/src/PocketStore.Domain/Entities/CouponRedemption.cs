using PocketStore.Domain.Common;

namespace PocketStore.Domain.Entities;

/// <summary>Records that a coupon was used by a user on an order.</summary>
public sealed class CouponRedemption : Entity
{
    private CouponRedemption()
    {
    }

    /// <summary>Gets the coupon id.</summary>
    public Guid CouponId { get; private set; }

    /// <summary>Gets the order id.</summary>
    public Guid OrderId { get; private set; }

    /// <summary>Gets the user id.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Creates a redemption record.</summary>
    /// <param name="couponId">Coupon id.</param>
    /// <param name="orderId">Order id.</param>
    /// <param name="userId">User id.</param>
    /// <returns>The record.</returns>
    public static CouponRedemption Create(Guid couponId, Guid orderId, Guid userId) => new()
    {
        CouponId = Guard.NotEmpty(couponId, nameof(CouponId)),
        OrderId = Guard.NotEmpty(orderId, nameof(OrderId)),
        UserId = Guard.NotEmpty(userId, nameof(UserId)),
    };
}
