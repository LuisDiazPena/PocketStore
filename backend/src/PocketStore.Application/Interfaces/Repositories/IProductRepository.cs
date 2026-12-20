using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Product aggregate persistence and atomic stock updates.</summary>
public interface IProductRepository
{
    /// <summary>Gets a product with images, specifications and variants, only if the vendor owns it.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="vendorId">Owning vendor (from claims).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked product, or <see langword="null"/>.</returns>
    Task<Product?> GetOwnedAsync(Guid productId, Guid vendorId, CancellationToken cancellationToken);

    /// <summary>Gets the product that contains a variant, only if the vendor owns it.</summary>
    /// <param name="variantId">Variant id.</param>
    /// <param name="vendorId">Owning vendor (from claims).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked product, or <see langword="null"/>.</returns>
    Task<Product?> GetOwnedByVariantAsync(Guid variantId, Guid vendorId, CancellationToken cancellationToken);

    /// <summary>Lists a vendor's products, newest first.</summary>
    /// <param name="vendorId">Vendor id.</param>
    /// <param name="page">1-based page.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of products.</returns>
    Task<PagedResult<VendorProductSummaryDto>> ListOwnedAsync(Guid vendorId, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Checks whether a product slug is taken.</summary>
    /// <param name="slug">Slug.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="true"/> if taken.</returns>
    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken);

    /// <summary>Checks whether a SKU is taken by any product.</summary>
    /// <param name="sku">Upper-cased SKU.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="true"/> if taken.</returns>
    Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken);

    /// <summary>Checks whether any variant of the product was ever ordered.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="true"/> if ordered.</returns>
    Task<bool> HasOrdersAsync(Guid productId, CancellationToken cancellationToken);

    /// <summary>Tracks a new product.</summary>
    /// <param name="product">The product.</param>
    void Add(Product product);

    /// <summary>Deletes a never-ordered product with its variants, cart lines and wishlist entries. Call inside a transaction.</summary>
    /// <param name="product">The tracked product.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the dependent rows are deleted and the product is marked.</returns>
    Task RemoveAsync(Product product, CancellationToken cancellationToken);

    /// <summary>Atomically takes stock: <c>Stock = Stock − qty WHERE Stock ≥ qty AND IsActive</c>.</summary>
    /// <param name="variantId">Variant id.</param>
    /// <param name="quantity">Units.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="false"/> if no row qualified.</returns>
    Task<bool> TryDecreaseStockAsync(Guid variantId, int quantity, CancellationToken cancellationToken);

    /// <summary>Atomically puts stock back.</summary>
    /// <param name="variantId">Variant id.</param>
    /// <param name="quantity">Units.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when updated.</returns>
    Task IncreaseStockAsync(Guid variantId, int quantity, CancellationToken cancellationToken);
}
