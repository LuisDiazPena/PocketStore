using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Services;

/// <summary>The caller's wishlist.</summary>
public sealed class WishlistService(IWishlistRepository wishlist, ICatalogQueries catalog, IUnitOfWork unitOfWork)
{
    /// <summary>Lists wishlisted products that are still visible, newest first.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Product cards.</returns>
    public async Task<IReadOnlyList<ProductSummaryDto>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        var ids = await wishlist.ListProductIdsAsync(userId, cancellationToken);
        var cards = (await catalog.GetSummariesAsync(ids, cancellationToken)).ToDictionary(c => c.Id);
        return ids.Where(cards.ContainsKey).Select(id => cards[id]).ToList();
    }

    /// <summary>Adds a visible product; adding it twice is a no-op.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when saved.</returns>
    /// <exception cref="NotFoundException">The product is not visible.</exception>
    public async Task AddAsync(Guid userId, Guid productId, CancellationToken cancellationToken)
    {
        if ((await catalog.GetSummariesAsync([productId], cancellationToken)).Count == 0)
        {
            throw new NotFoundException("Product");
        }

        if (await wishlist.GetAsync(userId, productId, cancellationToken) is null)
        {
            wishlist.Add(WishlistItem.Create(userId, productId));
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>Removes a product; removing a missing one is a no-op.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when saved.</returns>
    public async Task RemoveAsync(Guid userId, Guid productId, CancellationToken cancellationToken)
    {
        var item = await wishlist.GetAsync(userId, productId, cancellationToken);
        if (item is not null)
        {
            wishlist.Remove(item);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
