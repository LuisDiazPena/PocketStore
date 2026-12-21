using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="ICatalogQueries"/>. Search uses LIKE (§8: no full-text).</summary>
internal sealed class CatalogQueries(PocketStoreDbContext db) : ICatalogQueries
{
    private const string LikeEscape = "\\";

    /// <inheritdoc />
    public async Task<ProductSearchResult> SearchAsync(
        ProductSearchRequest request,
        IReadOnlyCollection<Guid>? categoryIds,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = Visible();
        var pattern = request.Q is null ? null : $"%{EscapeLike(request.Q)}%";
        if (pattern is not null)
        {
            query = query.Where(p => EF.Functions.Like(p.Name, pattern, LikeEscape)
                                     || EF.Functions.Like(p.Brand, pattern, LikeEscape)
                                     || EF.Functions.Like(p.Description, pattern, LikeEscape));
        }

        if (categoryIds is not null)
        {
            query = query.Where(p => categoryIds.Contains(p.CategoryId));
        }

        if (request.MinPrice is { } min)
        {
            query = query.Where(p => p.Variants.Where(v => v.IsActive).Min(v => v.Price) >= min);
        }

        if (request.MaxPrice is { } max)
        {
            query = query.Where(p => p.Variants.Where(v => v.IsActive).Min(v => v.Price) <= max);
        }

        if (request.InStock)
        {
            query = query.Where(p => p.Variants.Any(v => v.IsActive && v.Stock > 0));
        }

        if (request.MinRating is { } minRating)
        {
            query = query.Where(p => p.ReviewCount > 0 && p.AverageRating >= minRating);
        }

        var facets = await BuildFacetsAsync(query, cancellationToken);
        if (request.Brands.Length > 0)
        {
            query = query.Where(p => request.Brands.Contains(p.Brand));
        }

        if (request.VendorIds.Length > 0)
        {
            query = query.Where(p => request.VendorIds.Contains(p.VendorId));
        }

        var total = await query.CountAsync(cancellationToken);
        var ordered = request.Sort switch
        {
            ProductSort.PriceAsc => query.OrderBy(p => p.Variants.Where(v => v.IsActive).Min(v => v.Price)).ThenBy(p => p.Id),
            ProductSort.PriceDesc => query.OrderByDescending(p => p.Variants.Where(v => v.IsActive).Min(v => v.Price)).ThenBy(p => p.Id),
            ProductSort.Rating => query
                .OrderByDescending(p => p.AverageRating)
                .ThenByDescending(p => p.ReviewCount)
                .ThenBy(p => p.Id),
            ProductSort.Relevance when pattern is not null => query
                .OrderBy(p => EF.Functions.Like(p.Name, pattern, LikeEscape) ? 0 : 1)
                .ThenByDescending(p => p.CreatedAt)
                .ThenBy(p => p.Id),
            _ => query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id),
        };
        var items = await ordered
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(ToSummary())
            .ToListAsync(cancellationToken);
        return new ProductSearchResult(items, request.Page, request.PageSize, total, facets);
    }

    /// <inheritdoc />
    public async Task<ProductDetailDto?> GetProductBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        var product = await Visible()
            .AsNoTracking()
            .Include(p => p.Images)
            .Include(p => p.Specifications)
            .Include(p => p.Variants)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Slug == slug, cancellationToken);
        if (product is null)
        {
            return null;
        }

        var vendor = await db.Vendors
            .AsNoTracking()
            .Where(v => v.Id == product.VendorId)
            .Select(v => new VendorPublicDto(v.Id, v.StoreName, v.Slug, v.Description, v.LogoUrl))
            .FirstAsync(cancellationToken);
        var categories = await db.Categories.AsNoTracking().ToDictionaryAsync(c => c.Id, cancellationToken);
        var breadcrumb = new List<CategoryRefDto>();
        for (Guid? id = product.CategoryId; id is not null && categories.TryGetValue(id.Value, out var category); id = category.ParentId)
        {
            breadcrumb.Insert(0, new CategoryRefDto(category.Id, category.Name, category.Slug));
        }

        return new ProductDetailDto(
            product.Id,
            product.Slug,
            product.Name,
            product.Description,
            product.Brand,
            product.AverageRating,
            product.ReviewCount,
            breadcrumb,
            vendor,
            product.Images.OrderBy(i => i.SortOrder).Select(i => i.ToDto()).ToList(),
            product.Specifications.Select(s => new ProductSpecificationDto(s.Key, s.Value)).ToList(),
            product.Variants.Where(v => v.IsActive).OrderBy(v => v.Price).ThenBy(v => v.Sku, StringComparer.Ordinal).Select(v => v.ToDto()).ToList());
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<Guid, VariantSnapshot>> GetVariantSnapshotsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken)
    {
        if (variantIds.Count == 0)
        {
            return new Dictionary<Guid, VariantSnapshot>();
        }

        var rows = await (
                from v in db.ProductVariants.AsNoTracking()
                where variantIds.Contains(v.Id)
                join p in db.Products on v.ProductId equals p.Id
                join vendor in db.Vendors on p.VendorId equals vendor.Id
                select new
                {
                    v.Id,
                    ProductId = p.Id,
                    p.Slug,
                    p.Name,
                    VendorId = vendor.Id,
                    vendor.StoreName,
                    v.Sku,
                    v.Size,
                    v.Color,
                    v.Model,
                    ImageUrl = p.Images.Where(i => i.IsMain).Select(i => i.Url).FirstOrDefault(),
                    v.Price,
                    v.Stock,
                    IsPurchasable = v.IsActive && p.IsActive && vendor.Status == VendorStatus.Approved,
                })
            .ToListAsync(cancellationToken);
        return rows.ToDictionary(
            r => r.Id,
            r => new VariantSnapshot(
                r.Id,
                r.ProductId,
                r.Slug,
                r.Name,
                r.VendorId,
                r.StoreName,
                r.Sku,
                ProductVariant.BuildLabel(r.Size, r.Color, r.Model),
                r.ImageUrl,
                r.Price,
                r.Stock,
                r.IsPurchasable));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductSummaryDto>> GetSummariesAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken) =>
        productIds.Count == 0
            ? []
            : await Visible().Where(p => productIds.Contains(p.Id)).Select(ToSummary()).ToListAsync(cancellationToken);

    private static string EscapeLike(string value) => value
        .Replace(LikeEscape, LikeEscape + LikeEscape, StringComparison.Ordinal)
        .Replace("%", LikeEscape + "%", StringComparison.Ordinal)
        .Replace("_", LikeEscape + "_", StringComparison.Ordinal)
        .Replace("[", LikeEscape + "[", StringComparison.Ordinal);

    // Visible = listed product with at least one active variant from an approved vendor (§5 Vendors).
    private IQueryable<Product> Visible() => db.Products
        .AsNoTracking()
        .Where(p => p.IsActive
                    && p.Variants.Any(v => v.IsActive)
                    && db.Vendors.Any(v => v.Id == p.VendorId && v.Status == VendorStatus.Approved));

    private Expression<Func<Product, ProductSummaryDto>> ToSummary() => p => new ProductSummaryDto(
        p.Id,
        p.Slug,
        p.Name,
        p.Brand,
        p.VendorId,
        db.Vendors.Where(v => v.Id == p.VendorId).Select(v => v.StoreName).First(),
        p.Images.Where(i => i.IsMain).Select(i => i.Url).FirstOrDefault(),
        p.Variants.Where(v => v.IsActive).Min(v => v.Price),
        p.Variants.Any(v => v.IsActive && v.Stock > 0),
        p.AverageRating,
        p.ReviewCount);

    private async Task<SearchFacetsDto> BuildFacetsAsync(IQueryable<Product> query, CancellationToken cancellationToken)
    {
        var brands = await query
            .GroupBy(p => p.Brand)
            .Select(g => new { g.Key, Count = g.Count() })
            .OrderBy(g => g.Key)
            .ToListAsync(cancellationToken);
        var vendorCounts = await query
            .GroupBy(p => p.VendorId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var vendorIds = vendorCounts.Select(v => v.Key).ToList();
        var vendorNames = await db.Vendors.Where(v => vendorIds.Contains(v.Id)).ToDictionaryAsync(v => v.Id, v => v.StoreName, cancellationToken);

        // Range over active variant prices of the matching products; SQL Server cannot aggregate a nested MIN.
        var prices = db.ProductVariants.Where(v => v.IsActive && query.Select(p => p.Id).Contains(v.ProductId));
        var minPrice = await prices.MinAsync(v => (decimal?)v.Price, cancellationToken);
        var maxPrice = await prices.MaxAsync(v => (decimal?)v.Price, cancellationToken);

        return new SearchFacetsDto(
            brands.Select(b => new FacetValueDto(b.Key, b.Key, b.Count)).ToList(),
            vendorCounts
                .Select(v => new FacetValueDto(v.Key.ToString(), vendorNames.GetValueOrDefault(v.Key, string.Empty), v.Count))
                .OrderBy(v => v.Label, StringComparer.Ordinal)
                .ToList(),
            minPrice,
            maxPrice);
    }
}
