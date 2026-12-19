using PocketStore.Domain.Common;

namespace PocketStore.Domain.Entities;

/// <summary>A product saved by a user for later (unique per user and product).</summary>
public sealed class WishlistItem : Entity
{
    private WishlistItem()
    {
    }

    /// <summary>Gets the owner user id.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Gets the product id.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Creates a wishlist entry.</summary>
    /// <param name="userId">Owner user id.</param>
    /// <param name="productId">Product id.</param>
    /// <returns>The entry.</returns>
    public static WishlistItem Create(Guid userId, Guid productId) => new()
    {
        UserId = Guard.NotEmpty(userId, nameof(UserId)),
        ProductId = Guard.NotEmpty(productId, nameof(ProductId)),
    };
}
