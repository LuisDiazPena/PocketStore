using PocketStore.Domain.Common;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Entities;

/// <summary>The server-side cart of a user (one per user, one line per variant).</summary>
public sealed class Cart : Entity
{
    /// <summary>Maximum units of one variant in a cart.</summary>
    public const int MaxQuantityPerItem = 99;

    private readonly List<CartItem> _items = [];

    private Cart()
    {
    }

    /// <summary>Gets the owner user id.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Gets the cart lines.</summary>
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    /// <summary>Creates an empty cart.</summary>
    /// <param name="userId">Owner user id.</param>
    /// <returns>The cart.</returns>
    public static Cart Create(Guid userId) => new() { UserId = Guard.NotEmpty(userId, nameof(UserId)) };

    /// <summary>Adds units of a variant, accumulating onto an existing line.</summary>
    /// <param name="variantId">Variant id.</param>
    /// <param name="quantity">Units to add; positive.</param>
    /// <exception cref="DomainValidationException">The resulting quantity exceeds <see cref="MaxQuantityPerItem"/>.</exception>
    public void AddItem(Guid variantId, int quantity)
    {
        Guard.Positive(quantity, nameof(quantity));
        var existing = Find(variantId);
        SetItemQuantity(variantId, (existing?.Quantity ?? 0) + quantity);
    }

    /// <summary>Sets the quantity of a line, creating it when missing.</summary>
    /// <param name="variantId">Variant id.</param>
    /// <param name="quantity">Units, between 1 and <see cref="MaxQuantityPerItem"/>.</param>
    /// <exception cref="DomainValidationException">The quantity is out of range.</exception>
    public void SetItemQuantity(Guid variantId, int quantity)
    {
        if (quantity is < 1 or > MaxQuantityPerItem)
        {
            throw new DomainValidationException($"Quantity must be between 1 and {MaxQuantityPerItem}.");
        }

        var existing = Find(variantId);
        if (existing is null)
        {
            _items.Add(CartItem.Create(Id, Guard.NotEmpty(variantId, nameof(variantId)), quantity));
        }
        else
        {
            existing.SetQuantity(quantity);
        }
    }

    /// <summary>Removes a line; removing a missing line does nothing.</summary>
    /// <param name="variantId">Variant id.</param>
    public void RemoveItem(Guid variantId)
    {
        var existing = Find(variantId);
        if (existing is not null)
        {
            _items.Remove(existing);
        }
    }

    /// <summary>Removes every line.</summary>
    public void Clear() => _items.Clear();

    /// <summary>Merges a guest cart: quantities of the same variant are summed and capped at <see cref="MaxQuantityPerItem"/>.</summary>
    /// <param name="guestLines">Lines from the guest cart; non-positive quantities are ignored.</param>
    public void Merge(IEnumerable<CartLine> guestLines)
    {
        ArgumentNullException.ThrowIfNull(guestLines);
        foreach (var line in guestLines.Where(l => l.Quantity > 0 && l.VariantId != Guid.Empty))
        {
            var current = Find(line.VariantId)?.Quantity ?? 0;
            SetItemQuantity(line.VariantId, Math.Min(current + line.Quantity, MaxQuantityPerItem));
        }
    }

    private CartItem? Find(Guid variantId) => _items.FirstOrDefault(i => i.VariantId == variantId);
}
