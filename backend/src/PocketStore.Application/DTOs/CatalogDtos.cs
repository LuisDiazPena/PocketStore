namespace PocketStore.Application.DTOs;

/// <summary>A node of the category tree.</summary>
/// <param name="Id">Category id.</param>
/// <param name="Name">Name.</param>
/// <param name="Slug">Slug.</param>
/// <param name="ParentId">Parent id, null for roots.</param>
/// <param name="SortOrder">Order among siblings.</param>
/// <param name="Children">Child categories.</param>
public sealed record CategoryNodeDto(
    Guid Id,
    string Name,
    string Slug,
    Guid? ParentId,
    int SortOrder,
    IReadOnlyList<CategoryNodeDto> Children);

/// <summary>Product search parameters (§8).</summary>
public sealed record ProductSearchRequest
{
    /// <summary>Gets the free-text query over name, brand and description.</summary>
    public string? Q { get; init; }

    /// <summary>Gets the category filter; descendants are included.</summary>
    public Guid? CategoryId { get; init; }

    /// <summary>Gets the minimum price (DOP) of the cheapest active variant.</summary>
    public decimal? MinPrice { get; init; }

    /// <summary>Gets the maximum price (DOP) of the cheapest active variant.</summary>
    public decimal? MaxPrice { get; init; }

    /// <summary>Gets the brand filter (any of). An array, because MVC does not bind query lists into a pre-initialized read-only list.</summary>
    public string[] Brands { get; init; } = [];

    /// <summary>Gets the vendor filter (any of).</summary>
    public Guid[] VendorIds { get; init; } = [];

    /// <summary>Gets a value indicating whether only products with stock are returned.</summary>
    public bool InStock { get; init; }

    /// <summary>Gets the minimum average rating (1–4, "N stars and up"); null shows every product.</summary>
    public int? MinRating { get; init; }

    /// <summary>Gets the sort key: relevance, price_asc, price_desc, newest or rating.</summary>
    public string? Sort { get; init; }

    /// <summary>Gets the 1-based page.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the page size (max 50).</summary>
    public int PageSize { get; init; } = Common.Paging.DefaultPageSize;
}

/// <summary>Allowed values of <see cref="ProductSearchRequest.Sort"/>.</summary>
public static class ProductSort
{
    /// <summary>Name matches first, then newest.</summary>
    public const string Relevance = "relevance";

    /// <summary>Cheapest first.</summary>
    public const string PriceAsc = "price_asc";

    /// <summary>Most expensive first.</summary>
    public const string PriceDesc = "price_desc";

    /// <summary>Newest first.</summary>
    public const string Newest = "newest";

    /// <summary>Best rated first (average, then number of approved reviews).</summary>
    public const string Rating = "rating";

    /// <summary>Gets all allowed sort keys.</summary>
    public static IReadOnlyList<string> All { get; } = [Relevance, PriceAsc, PriceDesc, Newest, Rating];
}

/// <summary>A product card in search results and lists.</summary>
/// <param name="Id">Product id.</param>
/// <param name="Slug">Slug.</param>
/// <param name="Name">Name.</param>
/// <param name="Brand">Brand.</param>
/// <param name="VendorId">Vendor id.</param>
/// <param name="VendorName">Store name.</param>
/// <param name="MainImageUrl">Main image URL, if any.</param>
/// <param name="MinPrice">Cheapest active variant price (DOP).</param>
/// <param name="InStock">Whether any active variant has stock.</param>
/// <param name="AverageRating">Average approved rating (0 without reviews).</param>
/// <param name="ReviewCount">Approved reviews.</param>
public sealed record ProductSummaryDto(
    Guid Id,
    string Slug,
    string Name,
    string Brand,
    Guid VendorId,
    string VendorName,
    string? MainImageUrl,
    decimal MinPrice,
    bool InStock,
    decimal AverageRating,
    int ReviewCount);

/// <summary>A facet value with its count.</summary>
/// <param name="Value">Value used in the filter (brand name or vendor id).</param>
/// <param name="Label">Display label.</param>
/// <param name="Count">Matching products.</param>
public sealed record FacetValueDto(string Value, string Label, int Count);

/// <summary>Sidebar facets computed before brand/vendor filters so multi-select keeps working.</summary>
/// <param name="Brands">Brand facet.</param>
/// <param name="Vendors">Vendor facet.</param>
/// <param name="MinPrice">Lowest price in the result set.</param>
/// <param name="MaxPrice">Highest price in the result set.</param>
public sealed record SearchFacetsDto(
    IReadOnlyList<FacetValueDto> Brands,
    IReadOnlyList<FacetValueDto> Vendors,
    decimal? MinPrice,
    decimal? MaxPrice);

/// <summary>Search results: a page plus facets.</summary>
/// <param name="Items">Products on this page.</param>
/// <param name="Page">1-based page.</param>
/// <param name="PageSize">Page size.</param>
/// <param name="Total">Total matches.</param>
/// <param name="Facets">Facets.</param>
public sealed record ProductSearchResult(
    IReadOnlyList<ProductSummaryDto> Items,
    int Page,
    int PageSize,
    int Total,
    SearchFacetsDto Facets);

/// <summary>A product image.</summary>
/// <param name="Id">Image id.</param>
/// <param name="Url">HTTPS URL on an allowlisted host.</param>
/// <param name="AltText">Alternative text.</param>
/// <param name="SortOrder">Order.</param>
/// <param name="IsMain">Whether this is the main image.</param>
public sealed record ProductImageDto(Guid Id, string Url, string AltText, int SortOrder, bool IsMain);

/// <summary>A product specification row.</summary>
/// <param name="Key">Label.</param>
/// <param name="Value">Value.</param>
public sealed record ProductSpecificationDto(string Key, string Value);

/// <summary>A product variant.</summary>
/// <param name="Id">Variant id.</param>
/// <param name="Sku">SKU.</param>
/// <param name="Size">Size option.</param>
/// <param name="Color">Color option.</param>
/// <param name="Model">Model option.</param>
/// <param name="Label">Display label built from the options.</param>
/// <param name="Price">Price (DOP).</param>
/// <param name="Stock">Units available.</param>
/// <param name="IsActive">Whether the variant can be sold.</param>
public sealed record ProductVariantDto(
    Guid Id,
    string Sku,
    string? Size,
    string? Color,
    string? Model,
    string Label,
    decimal Price,
    int Stock,
    bool IsActive);

/// <summary>Public vendor information shown on the PDP.</summary>
/// <param name="Id">Vendor id.</param>
/// <param name="StoreName">Store name.</param>
/// <param name="Slug">Store slug.</param>
/// <param name="Description">Store description.</param>
/// <param name="LogoUrl">Logo URL.</param>
public sealed record VendorPublicDto(Guid Id, string StoreName, string Slug, string Description, string? LogoUrl);

/// <summary>A category reference (breadcrumb entry).</summary>
/// <param name="Id">Category id.</param>
/// <param name="Name">Name.</param>
/// <param name="Slug">Slug.</param>
public sealed record CategoryRefDto(Guid Id, string Name, string Slug);

/// <summary>Product detail page data.</summary>
/// <param name="Id">Product id.</param>
/// <param name="Slug">Slug.</param>
/// <param name="Name">Name.</param>
/// <param name="Description">Description.</param>
/// <param name="Brand">Brand.</param>
/// <param name="AverageRating">Average rating.</param>
/// <param name="ReviewCount">Review count.</param>
/// <param name="Breadcrumb">Category path from the root.</param>
/// <param name="Vendor">Vendor.</param>
/// <param name="Images">Images by sort order.</param>
/// <param name="Specifications">Specifications.</param>
/// <param name="Variants">Active variants.</param>
public sealed record ProductDetailDto(
    Guid Id,
    string Slug,
    string Name,
    string Description,
    string Brand,
    decimal AverageRating,
    int ReviewCount,
    IReadOnlyList<CategoryRefDto> Breadcrumb,
    VendorPublicDto Vendor,
    IReadOnlyList<ProductImageDto> Images,
    IReadOnlyList<ProductSpecificationDto> Specifications,
    IReadOnlyList<ProductVariantDto> Variants);

/// <summary>Catalog facts about a variant needed to price a cart (read model).</summary>
/// <param name="VariantId">Variant id.</param>
/// <param name="ProductId">Product id.</param>
/// <param name="ProductSlug">Product slug.</param>
/// <param name="ProductName">Product name.</param>
/// <param name="VendorId">Vendor id.</param>
/// <param name="VendorName">Store name.</param>
/// <param name="Sku">SKU.</param>
/// <param name="Label">Variant label.</param>
/// <param name="ImageUrl">Main image URL, if any.</param>
/// <param name="Price">Current price (DOP).</param>
/// <param name="Stock">Units available.</param>
/// <param name="IsPurchasable">Variant and product active and vendor approved.</param>
public sealed record VariantSnapshot(
    Guid VariantId,
    Guid ProductId,
    string ProductSlug,
    string ProductName,
    Guid VendorId,
    string VendorName,
    string Sku,
    string Label,
    string? ImageUrl,
    decimal Price,
    int Stock,
    bool IsPurchasable);
