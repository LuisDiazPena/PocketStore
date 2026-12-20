using PocketStore.Domain.Entities;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Wishlist persistence.</summary>
public interface IWishlistRepository
{
    /// <summary>Lists the product ids in a user's wishlist, newest first.</summary>
    /// <param name="userId">Owner.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Product ids.</returns>
    Task<IReadOnlyList<Guid>> ListProductIdsAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Gets a wishlist entry.</summary>
    /// <param name="userId">Owner.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked entry, or <see langword="null"/>.</returns>
    Task<WishlistItem?> GetAsync(Guid userId, Guid productId, CancellationToken cancellationToken);

    /// <summary>Tracks a new entry.</summary>
    /// <param name="item">The entry.</param>
    void Add(WishlistItem item);

    /// <summary>Marks an entry for deletion.</summary>
    /// <param name="item">The entry.</param>
    void Remove(WishlistItem item);
}
