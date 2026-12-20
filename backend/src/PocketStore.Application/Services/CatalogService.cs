using PocketStore.Application.Common;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;

namespace PocketStore.Application.Services;

/// <summary>Public catalog: search with facets and product detail.</summary>
public sealed class CatalogService(ICatalogQueries catalog, ICategoryRepository categories)
{
    /// <summary>Searches visible products.</summary>
    /// <param name="request">Search parameters (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of products with facets.</returns>
    public async Task<ProductSearchResult> SearchAsync(ProductSearchRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var (page, pageSize) = Paging.Normalize(request.Page, request.PageSize);
        var normalized = request with
        {
            Q = string.IsNullOrWhiteSpace(request.Q) ? null : request.Q.Trim(),
            Sort = ProductSort.All.Contains(request.Sort ?? string.Empty) ? request.Sort : ProductSort.Relevance,
            Brands = request.Brands.Where(b => !string.IsNullOrWhiteSpace(b)).Select(b => b.Trim()).Distinct().ToArray(),
            VendorIds = request.VendorIds.Distinct().ToArray(),
            Page = page,
            PageSize = pageSize,
        };

        IReadOnlyCollection<Guid>? categoryIds = null;
        if (normalized.CategoryId is { } categoryId)
        {
            categoryIds = (await categories.ListAllAsync(cancellationToken)).DescendantIds(categoryId);
            if (categoryIds.Count == 0)
            {
                return new ProductSearchResult([], page, pageSize, 0, new SearchFacetsDto([], [], null, null));
            }
        }

        return await catalog.SearchAsync(normalized, categoryIds, cancellationToken);
    }

    /// <summary>Gets a visible product by slug.</summary>
    /// <param name="slug">Slug from the URL.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product detail.</returns>
    /// <exception cref="NotFoundException">No visible product has that slug.</exception>
    public async Task<ProductDetailDto> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        string normalized;
        try
        {
            normalized = SlugNormalizer.Normalize(slug);
        }
        catch (DomainValidationException)
        {
            throw new NotFoundException("Product");
        }

        return await catalog.GetProductBySlugAsync(normalized, cancellationToken) ?? throw new NotFoundException("Product");
    }
}
