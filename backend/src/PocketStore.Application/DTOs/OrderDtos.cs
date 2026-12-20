using PocketStore.Domain.Enums;

namespace PocketStore.Application.DTOs;

/// <summary>An order in the customer's history list.</summary>
/// <param name="Id">Order id.</param>
/// <param name="OrderNumber">Order number.</param>
/// <param name="CreatedAt">Placement time (UTC).</param>
/// <param name="Status">Derived order status.</param>
/// <param name="PaymentStatus">Payment status.</param>
/// <param name="GrandTotal">Grand total (DOP).</param>
/// <param name="DisplayCurrency">Currency chosen at checkout.</param>
/// <param name="UsdToDopRate">Rate snapshot.</param>
/// <param name="ItemCount">Total units.</param>
public sealed record OrderSummaryDto(
    Guid Id,
    string OrderNumber,
    DateTime CreatedAt,
    OrderStatus Status,
    PaymentStatus PaymentStatus,
    decimal GrandTotal,
    DisplayCurrency DisplayCurrency,
    decimal UsdToDopRate,
    int ItemCount);

/// <summary>An order line snapshot.</summary>
/// <param name="Id">Order item id.</param>
/// <param name="VariantId">Variant id.</param>
/// <param name="ProductName">Product name at purchase time.</param>
/// <param name="VariantLabel">Variant label at purchase time.</param>
/// <param name="Sku">SKU at purchase time.</param>
/// <param name="ImageUrl">Image at purchase time.</param>
/// <param name="UnitPrice">Unit price (DOP).</param>
/// <param name="Quantity">Units.</param>
/// <param name="LineTotal">Line total (DOP).</param>
public sealed record OrderItemDto(
    Guid Id,
    Guid VariantId,
    string ProductName,
    string VariantLabel,
    string Sku,
    string ImageUrl,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

/// <summary>A status timeline entry.</summary>
/// <param name="From">Previous status (null on creation).</param>
/// <param name="To">New status.</param>
/// <param name="At">Time (UTC).</param>
/// <param name="Note">Optional note.</param>
public sealed record StatusChangeDto(VendorOrderStatus? From, VendorOrderStatus To, DateTime At, string? Note);

/// <summary>A vendor's part of an order.</summary>
/// <param name="Id">Vendor order id.</param>
/// <param name="VendorId">Vendor id.</param>
/// <param name="VendorName">Store name.</param>
/// <param name="Status">Status.</param>
/// <param name="Amounts">Amounts (DOP).</param>
/// <param name="Items">Lines.</param>
/// <param name="History">Timeline, oldest first.</param>
public sealed record VendorOrderDto(
    Guid Id,
    Guid VendorId,
    string VendorName,
    VendorOrderStatus Status,
    AmountsDto Amounts,
    IReadOnlyList<OrderItemDto> Items,
    IReadOnlyList<StatusChangeDto> History);

/// <summary>Order detail for the customer.</summary>
/// <param name="Id">Order id.</param>
/// <param name="OrderNumber">Order number.</param>
/// <param name="CreatedAt">Placement time (UTC).</param>
/// <param name="Status">Derived status.</param>
/// <param name="PaymentMethod">Payment method.</param>
/// <param name="PaymentStatus">Payment status.</param>
/// <param name="CardBrand">Card brand, if paid by card.</param>
/// <param name="CardLast4">Card last 4, if paid by card.</param>
/// <param name="ShippingAddress">Shipping address snapshot.</param>
/// <param name="CouponCode">Coupon used.</param>
/// <param name="Amounts">Amounts (DOP).</param>
/// <param name="DisplayCurrency">Currency chosen at checkout.</param>
/// <param name="UsdToDopRate">Rate snapshot.</param>
/// <param name="TaxRate">Tax rate snapshot.</param>
/// <param name="VendorOrders">Vendor orders.</param>
public sealed record OrderDetailDto(
    Guid Id,
    string OrderNumber,
    DateTime CreatedAt,
    OrderStatus Status,
    PaymentMethod PaymentMethod,
    PaymentStatus PaymentStatus,
    string? CardBrand,
    string? CardLast4,
    ShippingAddressDto ShippingAddress,
    string? CouponCode,
    AmountsDto Amounts,
    DisplayCurrency DisplayCurrency,
    decimal UsdToDopRate,
    decimal TaxRate,
    IReadOnlyList<VendorOrderDto> VendorOrders);

/// <summary>A shipping address snapshot.</summary>
/// <param name="FullName">Recipient.</param>
/// <param name="Phone">Phone.</param>
/// <param name="Line1">Line 1.</param>
/// <param name="Line2">Line 2.</param>
/// <param name="City">City.</param>
/// <param name="Province">Province.</param>
/// <param name="PostalCode">Postal code.</param>
/// <param name="Country">Country.</param>
public sealed record ShippingAddressDto(
    string FullName,
    string Phone,
    string Line1,
    string? Line2,
    string City,
    string Province,
    string? PostalCode,
    string Country);

/// <summary>Order list filter for the customer.</summary>
/// <param name="Page">1-based page.</param>
/// <param name="PageSize">Page size (max 50).</param>
public sealed record PageRequest(int Page = 1, int PageSize = Common.Paging.DefaultPageSize);
