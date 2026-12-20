using PocketStore.Domain.Enums;

namespace PocketStore.Application.DTOs;

/// <summary>A variant definition sent by a vendor.</summary>
/// <param name="Sku">SKU (unique, upper-cased).</param>
/// <param name="Size">Size option.</param>
/// <param name="Color">Color option.</param>
/// <param name="Model">Model option.</param>
/// <param name="Price">Price (DOP, 2 decimals).</param>
/// <param name="Stock">Initial stock.</param>
public sealed record VariantRequest(string Sku, string? Size, string? Color, string? Model, decimal Price, int Stock);

/// <summary>Changes to a variant's options and price; stock has its own endpoint.</summary>
/// <param name="Size">Size option.</param>
/// <param name="Color">Color option.</param>
/// <param name="Model">Model option.</param>
/// <param name="Price">Price (DOP).</param>
/// <param name="IsActive">Whether the variant can be sold.</param>
public sealed record UpdateVariantRequest(string? Size, string? Color, string? Model, decimal Price, bool IsActive);

/// <summary>Sets a variant's stock.</summary>
/// <param name="Stock">Units available (≥ 0).</param>
public sealed record UpdateStockRequest(int Stock);

/// <summary>An image to attach to a product.</summary>
/// <param name="Url">HTTPS URL on an allowlisted host.</param>
/// <param name="AltText">Alternative text.</param>
/// <param name="IsMain">Whether it becomes the main image.</param>
public sealed record ProductImageRequest(string Url, string AltText, bool IsMain);

/// <summary>Creates a product with its first variant.</summary>
/// <param name="CategoryId">Category id.</param>
/// <param name="Name">Name.</param>
/// <param name="Description">Description.</param>
/// <param name="Brand">Brand.</param>
/// <param name="FirstVariant">First variant (every product needs one).</param>
/// <param name="Images">Optional images.</param>
/// <param name="Specifications">Optional specifications.</param>
public sealed record CreateProductRequest(
    Guid CategoryId,
    string Name,
    string Description,
    string Brand,
    VariantRequest FirstVariant,
    IReadOnlyList<ProductImageRequest>? Images,
    IReadOnlyList<ProductSpecificationDto>? Specifications);

/// <summary>Updates a product's details.</summary>
/// <param name="CategoryId">Category id.</param>
/// <param name="Name">Name.</param>
/// <param name="Description">Description.</param>
/// <param name="Brand">Brand.</param>
/// <param name="IsActive">Whether the product is listed.</param>
public sealed record UpdateProductRequest(Guid CategoryId, string Name, string Description, string Brand, bool IsActive);

/// <summary>Replaces all specifications of a product.</summary>
/// <param name="Specifications">The new specifications.</param>
public sealed record ReplaceSpecificationsRequest(IReadOnlyList<ProductSpecificationDto> Specifications);

/// <summary>A product in the vendor panel list.</summary>
/// <param name="Id">Product id.</param>
/// <param name="Slug">Slug.</param>
/// <param name="Name">Name.</param>
/// <param name="Brand">Brand.</param>
/// <param name="CategoryId">Category id.</param>
/// <param name="IsActive">Whether it is listed.</param>
/// <param name="MainImageUrl">Main image.</param>
/// <param name="MinPrice">Cheapest active variant price, 0 if none.</param>
/// <param name="TotalStock">Stock across variants.</param>
/// <param name="VariantCount">Number of variants.</param>
public sealed record VendorProductSummaryDto(
    Guid Id,
    string Slug,
    string Name,
    string Brand,
    Guid CategoryId,
    bool IsActive,
    string? MainImageUrl,
    decimal MinPrice,
    int TotalStock,
    int VariantCount);

/// <summary>Full product data for editing in the vendor panel.</summary>
/// <param name="Id">Product id.</param>
/// <param name="Slug">Slug.</param>
/// <param name="CategoryId">Category id.</param>
/// <param name="Name">Name.</param>
/// <param name="Description">Description.</param>
/// <param name="Brand">Brand.</param>
/// <param name="IsActive">Whether it is listed.</param>
/// <param name="Images">Images.</param>
/// <param name="Specifications">Specifications.</param>
/// <param name="Variants">All variants, including inactive ones.</param>
public sealed record VendorProductDto(
    Guid Id,
    string Slug,
    Guid CategoryId,
    string Name,
    string Description,
    string Brand,
    bool IsActive,
    IReadOnlyList<ProductImageDto> Images,
    IReadOnlyList<ProductSpecificationDto> Specifications,
    IReadOnlyList<ProductVariantDto> Variants);

/// <summary>Vendor order list filter.</summary>
/// <param name="Status">Optional status filter.</param>
/// <param name="Page">1-based page.</param>
/// <param name="PageSize">Page size (max 50).</param>
public sealed record VendorOrderListRequest(VendorOrderStatus? Status, int Page = 1, int PageSize = Common.Paging.DefaultPageSize);

/// <summary>A vendor order in the vendor panel.</summary>
/// <param name="Id">Vendor order id.</param>
/// <param name="OrderId">Parent order id.</param>
/// <param name="OrderNumber">Parent order number.</param>
/// <param name="CreatedAt">Placement time (UTC).</param>
/// <param name="Status">Status.</param>
/// <param name="PaymentMethod">Parent payment method.</param>
/// <param name="Amounts">Amounts (DOP).</param>
/// <param name="ShippingAddress">Where to ship.</param>
/// <param name="Items">Lines.</param>
/// <param name="History">Timeline.</param>
public sealed record VendorPanelOrderDto(
    Guid Id,
    Guid OrderId,
    string OrderNumber,
    DateTime CreatedAt,
    VendorOrderStatus Status,
    PaymentMethod PaymentMethod,
    AmountsDto Amounts,
    ShippingAddressDto ShippingAddress,
    IReadOnlyList<OrderItemDto> Items,
    IReadOnlyList<StatusChangeDto> History);

/// <summary>A vendor's status change request.</summary>
/// <param name="Status">Target status.</param>
/// <param name="Note">Optional note.</param>
public sealed record ChangeVendorOrderStatusRequest(VendorOrderStatus Status, string? Note);

/// <summary>A count per status.</summary>
/// <param name="Status">Status name.</param>
/// <param name="Count">Count.</param>
public sealed record StatusCountDto(string Status, int Count);

/// <summary>Vendor dashboard figures.</summary>
/// <param name="StoreName">Store name.</param>
/// <param name="VendorStatus">Vendor status.</param>
/// <param name="ProductCount">Products.</param>
/// <param name="ActiveProductCount">Listed products.</param>
/// <param name="LowStockVariantCount">Active variants with stock at or below the low-stock threshold.</param>
/// <param name="OrdersByStatus">Vendor orders per status.</param>
/// <param name="Revenue">Sum of totals of non-cancelled vendor orders (DOP).</param>
public sealed record VendorDashboardDto(
    string StoreName,
    VendorStatus VendorStatus,
    int ProductCount,
    int ActiveProductCount,
    int LowStockVariantCount,
    IReadOnlyList<StatusCountDto> OrdersByStatus,
    decimal Revenue);
