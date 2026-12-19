using PocketStore.Domain.Common;

namespace PocketStore.Domain.Entities;

/// <summary>A line of a cart.</summary>
public sealed class CartItem : Entity
{
    private CartItem()
    {
    }

    /// <summary>Gets the cart id.</summary>
    public Guid CartId { get; private set; }

    /// <summary>Gets the variant id.</summary>
    public Guid VariantId { get; private set; }

    /// <summary>Gets the units in the cart.</summary>
    public int Quantity { get; private set; }

    internal static CartItem Create(Guid cartId, Guid variantId, int quantity) =>
        new() { CartId = cartId, VariantId = variantId, Quantity = quantity };

    internal void SetQuantity(int quantity) => Quantity = quantity;
}
