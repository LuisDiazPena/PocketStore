namespace PocketStore.Application.DTOs;

/// <summary>Adds units of a variant to the cart.</summary>
/// <param name="VariantId">Variant id.</param>
/// <param name="Quantity">Units to add.</param>
public sealed record AddCartItemRequest(Guid VariantId, int Quantity);

/// <summary>Sets the quantity of a cart line.</summary>
/// <param name="Quantity">New quantity.</param>
public sealed record UpdateCartItemRequest(int Quantity);

/// <summary>A guest cart line sent on login.</summary>
/// <param name="VariantId">Variant id.</param>
/// <param name="Quantity">Units.</param>
public sealed record GuestCartItem(Guid VariantId, int Quantity);

/// <summary>Guest cart lines to merge into the server cart.</summary>
/// <param name="Items">Guest lines.</param>
public sealed record MergeCartRequest(IReadOnlyList<GuestCartItem> Items);

/// <summary>A cart line with live catalog data.</summary>
/// <param name="VariantId">Variant id.</param>
/// <param name="ProductId">Product id.</param>
/// <param name="ProductSlug">Product slug.</param>
/// <param name="ProductName">Product name.</param>
/// <param name="VariantLabel">Variant label.</param>
/// <param name="Sku">SKU.</param>
/// <param name="ImageUrl">Image URL.</param>
/// <param name="VendorId">Vendor id.</param>
/// <param name="VendorName">Store name.</param>
/// <param name="UnitPrice">Current price (DOP).</param>
/// <param name="Quantity">Units in the cart.</param>
/// <param name="LineTotal">Rounded line total (DOP).</param>
/// <param name="Stock">Units available.</param>
/// <param name="IsAvailable">Purchasable and enough stock for the quantity.</param>
public sealed record CartLineDto(
    Guid VariantId,
    Guid ProductId,
    string ProductSlug,
    string ProductName,
    string VariantLabel,
    string Sku,
    string? ImageUrl,
    Guid VendorId,
    string VendorName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal,
    int Stock,
    bool IsAvailable);

/// <summary>The caller's cart.</summary>
/// <param name="Items">Lines.</param>
/// <param name="ItemCount">Total units.</param>
/// <param name="Subtotal">Sum of line totals (DOP, before discount, shipping and tax).</param>
public sealed record CartDto(IReadOnlyList<CartLineDto> Items, int ItemCount, decimal Subtotal);
