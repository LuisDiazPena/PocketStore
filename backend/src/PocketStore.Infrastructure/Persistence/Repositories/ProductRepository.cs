using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IProductRepository"/>; stock changes are single conditional UPDATEs.</summary>
internal sealed class ProductRepository(PocketStoreDbContext db) : IProductRepository
{
    /// <inheritdoc />
    public Task<Product?> GetOwnedAsync(Guid productId, Guid vendorId, CancellationToken cancellationToken) =>
        db.Products
            .Include(p => p.Images)
            .Include(p => p.Specifications)
            .Include(p => p.Variants)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == productId && p.VendorId == vendorId, cancellationToken);

    /// <inheritdoc />
    public async Task<Product?> GetOwnedByVariantAsync(Guid variantId, Guid vendorId, CancellationToken cancellationToken)
    {
        var productId = await db.ProductVariants
            .Where(v => v.Id == variantId)
            .Select(v => (Guid?)v.ProductId)
            .FirstOrDefaultAsync(cancellationToken);
        return productId is null ? null : await GetOwnedAsync(productId.Value, vendorId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResult<VendorProductSummaryDto>> ListOwnedAsync(Guid vendorId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var owned = db.Products.AsNoTracking().Where(p => p.VendorId == vendorId);
        var total = await owned.CountAsync(cancellationToken);
        var items = await owned
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new VendorProductSummaryDto(
                p.Id,
                p.Slug,
                p.Name,
                p.Brand,
                p.CategoryId,
                p.IsActive,
                p.Images.Where(i => i.IsMain).Select(i => i.Url).FirstOrDefault(),
                p.Variants.Where(v => v.IsActive).Min(v => (decimal?)v.Price) ?? 0m,
                p.Variants.Sum(v => v.Stock),
                p.Variants.Count))
            .ToListAsync(cancellationToken);
        return new PagedResult<VendorProductSummaryDto>(items, page, pageSize, total);
    }

    /// <inheritdoc />
    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken) =>
        db.Products.AnyAsync(p => p.Slug == slug, cancellationToken);

    /// <inheritdoc />
    public Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken) =>
        db.ProductVariants.AnyAsync(v => v.Sku == sku, cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasOrdersAsync(Guid productId, CancellationToken cancellationToken) =>
        db.OrderItems.AnyAsync(
            i => db.ProductVariants.Any(v => v.Id == i.VariantId && v.ProductId == productId),
            cancellationToken);

    /// <inheritdoc />
    public void Add(Product product) => db.Products.Add(product);

    /// <inheritdoc />
    public async Task RemoveAsync(Product product, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);
        var variantIds = product.Variants.Select(v => v.Id).ToList();
        await db.Set<CartItem>().Where(i => variantIds.Contains(i.VariantId)).ExecuteDeleteAsync(cancellationToken);
        await db.WishlistItems.Where(w => w.ProductId == product.Id).ExecuteDeleteAsync(cancellationToken);

        // Variants use Restrict (D-020), so they are removed explicitly before their product.
        db.ProductVariants.RemoveRange(product.Variants);
        db.Products.Remove(product);
    }

    /// <inheritdoc />
    public async Task<bool> TryDecreaseStockAsync(Guid variantId, int quantity, CancellationToken cancellationToken) =>
        await db.ProductVariants
            .Where(v => v.Id == variantId && v.Stock >= quantity && v.IsActive)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Stock, v => v.Stock - quantity), cancellationToken) == 1;

    /// <inheritdoc />
    public Task IncreaseStockAsync(Guid variantId, int quantity, CancellationToken cancellationToken) =>
        db.ProductVariants
            .Where(v => v.Id == variantId)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Stock, v => v.Stock + quantity), cancellationToken);
}
