using PocketStore.Domain.Enums;

namespace PocketStore.Application.DTOs;

/// <summary>Admin vendor list filter.</summary>
/// <param name="Status">Optional status filter.</param>
/// <param name="Page">1-based page.</param>
/// <param name="PageSize">Page size (max 50).</param>
public sealed record VendorListRequest(VendorStatus? Status, int Page = 1, int PageSize = Common.Paging.DefaultPageSize);

/// <summary>A vendor as the admin sees it.</summary>
/// <param name="Id">Vendor id.</param>
/// <param name="UserId">Owner user id.</param>
/// <param name="OwnerEmail">Owner email.</param>
/// <param name="StoreName">Store name.</param>
/// <param name="Slug">Slug.</param>
/// <param name="Description">Description.</param>
/// <param name="Status">Status.</param>
/// <param name="CreatedAt">Application time (UTC).</param>
/// <param name="ApprovedAt">Approval time (UTC).</param>
public sealed record AdminVendorDto(
    Guid Id,
    Guid UserId,
    string OwnerEmail,
    string StoreName,
    string Slug,
    string Description,
    VendorStatus Status,
    DateTime CreatedAt,
    DateTime? ApprovedAt);

/// <summary>Creates or updates a category.</summary>
/// <param name="Name">Name.</param>
/// <param name="ParentId">Parent id (null for a root).</param>
/// <param name="SortOrder">Order among siblings.</param>
public sealed record CategoryRequest(string Name, Guid? ParentId, int SortOrder);

/// <summary>Creates or updates a coupon.</summary>
/// <param name="Code">Code (normalized to upper case).</param>
/// <param name="Type">Percentage or fixed amount.</param>
/// <param name="Value">Percent (≤100) or amount in DOP.</param>
/// <param name="MinOrderAmount">Optional minimum subtotal.</param>
/// <param name="StartsAt">Start (UTC, inclusive).</param>
/// <param name="ExpiresAt">Expiry (UTC, exclusive).</param>
/// <param name="UsageLimit">Optional usage limit.</param>
/// <param name="IsActive">Whether it can be used.</param>
public sealed record CouponRequest(
    string Code,
    CouponType Type,
    decimal Value,
    decimal? MinOrderAmount,
    DateTime StartsAt,
    DateTime ExpiresAt,
    int? UsageLimit,
    bool IsActive);

/// <summary>A coupon as the admin sees it.</summary>
/// <param name="Id">Coupon id.</param>
/// <param name="Code">Code.</param>
/// <param name="Type">Type.</param>
/// <param name="Value">Value.</param>
/// <param name="MinOrderAmount">Minimum subtotal.</param>
/// <param name="StartsAt">Start (UTC).</param>
/// <param name="ExpiresAt">Expiry (UTC).</param>
/// <param name="UsageLimit">Usage limit.</param>
/// <param name="UsedCount">Times used.</param>
/// <param name="IsActive">Whether it can be used.</param>
public sealed record CouponDto(
    Guid Id,
    string Code,
    CouponType Type,
    decimal Value,
    decimal? MinOrderAmount,
    DateTime StartsAt,
    DateTime ExpiresAt,
    int? UsageLimit,
    int UsedCount,
    bool IsActive);

/// <summary>Store settings (public and admin).</summary>
/// <param name="TaxRate">Tax rate (0–1).</param>
/// <param name="ShippingFeePerVendor">Shipping fee per vendor (DOP).</param>
/// <param name="FreeShippingThreshold">Vendor subtotal for free shipping (DOP).</param>
/// <param name="UsdToDopRate">DOP per USD.</param>
public sealed record StoreSettingsDto(decimal TaxRate, decimal ShippingFeePerVendor, decimal FreeShippingThreshold, decimal UsdToDopRate);

/// <summary>A product's sales in the metrics.</summary>
/// <param name="ProductId">Product id.</param>
/// <param name="ProductName">Product name.</param>
/// <param name="UnitsSold">Units in non-cancelled vendor orders.</param>
/// <param name="Revenue">Line totals (DOP).</param>
public sealed record TopProductDto(Guid ProductId, string ProductName, int UnitsSold, decimal Revenue);

/// <summary>Admin metrics (§11 Phase 7).</summary>
/// <param name="Gmv">Grand totals of non-cancelled orders (DOP).</param>
/// <param name="OrderCount">All orders.</param>
/// <param name="OrdersByStatus">Orders per status.</param>
/// <param name="TopProducts">Best sellers by units.</param>
/// <param name="PendingVendors">Vendors awaiting approval.</param>
public sealed record AdminMetricsDto(
    decimal Gmv,
    int OrderCount,
    IReadOnlyList<StatusCountDto> OrdersByStatus,
    IReadOnlyList<TopProductDto> TopProducts,
    IReadOnlyList<AdminVendorDto> PendingVendors);
