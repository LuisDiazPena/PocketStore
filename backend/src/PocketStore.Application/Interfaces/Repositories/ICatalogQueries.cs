using PocketStore.Application.DTOs;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Read-only catalog queries. Only products of approved vendors are ever visible or purchasable.</summary>
public interface ICatalogQueries
{
    /// <summary>Searches visible products.</summary>
    /// <param name="request">Search parameters (already normalized).</param>
    /// <param name="categoryIds">Category ids to include (a category plus its descendants), or <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page with facets.</returns>
    Task<ProductSearchResult> SearchAsync(ProductSearchRequest request, IReadOnlyCollection<Guid>? categoryIds, CancellationToken cancellationToken);

    /// <summary>Gets a visible product's detail by slug.</summary>
    /// <param name="slug">Normalized slug.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The detail, or <see langword="null"/>.</returns>
    Task<ProductDetailDto?> GetProductBySlugAsync(string slug, CancellationToken cancellationToken);

    /// <summary>Gets live catalog data for variants, visible or not.</summary>
    /// <param name="variantIds">Variant ids.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Snapshots keyed by variant id; unknown ids are absent.</returns>
    Task<IReadOnlyDictionary<Guid, VariantSnapshot>> GetVariantSnapshotsAsync(IReadOnlyCollection<Guid> variantIds, CancellationToken cancellationToken);

    /// <summary>Gets product cards for visible products, in no particular order.</summary>
    /// <param name="productIds">Product ids.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Cards of the visible products among the ids.</returns>
    Task<IReadOnlyList<ProductSummaryDto>> GetSummariesAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken);
}
