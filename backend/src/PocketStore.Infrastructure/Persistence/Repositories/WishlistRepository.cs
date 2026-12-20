using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IWishlistRepository"/>.</summary>
internal sealed class WishlistRepository(PocketStoreDbContext db) : IWishlistRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Guid>> ListProductIdsAsync(Guid userId, CancellationToken cancellationToken) =>
        await db.WishlistItems
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .Select(w => w.ProductId)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<WishlistItem?> GetAsync(Guid userId, Guid productId, CancellationToken cancellationToken) =>
        db.WishlistItems.FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId, cancellationToken);

    /// <inheritdoc />
    public void Add(WishlistItem item) => db.WishlistItems.Add(item);

    /// <inheritdoc />
    public void Remove(WishlistItem item) => db.WishlistItems.Remove(item);
}
