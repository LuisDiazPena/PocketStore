using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Mapping;

/// <summary>Manual mappings for admin types.</summary>
public static class AdminMappings
{
    /// <summary>Maps a coupon.</summary>
    /// <param name="coupon">The coupon.</param>
    /// <returns>The DTO.</returns>
    public static CouponDto ToDto(this Coupon coupon) => new(
        coupon.Id,
        coupon.Code,
        coupon.Type,
        coupon.Value,
        coupon.MinOrderAmount,
        coupon.StartsAt,
        coupon.ExpiresAt,
        coupon.UsageLimit,
        coupon.UsedCount,
        coupon.IsActive);

    /// <summary>Maps the store settings.</summary>
    /// <param name="settings">The settings.</param>
    /// <returns>The DTO.</returns>
    public static StoreSettingsDto ToDto(this StoreSettings settings) =>
        new(settings.TaxRate, settings.ShippingFeePerVendor, settings.FreeShippingThreshold, settings.UsdToDopRate);
}
