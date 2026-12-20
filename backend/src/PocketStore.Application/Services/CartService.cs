using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Common;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Services;

/// <summary>The caller's server cart, including the guest cart merge on login.</summary>
public sealed class CartService(ICartRepository carts, ICatalogQueries catalog, IUnitOfWork unitOfWork)
{
    /// <summary>Gets the cart with live prices and availability.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cart (empty if none exists yet).</returns>
    public async Task<CartDto> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var cart = await carts.GetByUserAsync(userId, cancellationToken);
        return cart is null ? new CartDto([], 0, 0m) : await ToDtoAsync(cart, cancellationToken);
    }

    /// <summary>Adds units of a purchasable variant.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="request">Variant and quantity (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated cart.</returns>
    /// <exception cref="NotFoundException">The variant is not purchasable.</exception>
    /// <exception cref="ConflictException">Not enough stock.</exception>
    public async Task<CartDto> AddItemAsync(Guid userId, AddCartItemRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var variant = await GetPurchasableAsync(request.VariantId, cancellationToken);
        var cart = await GetOrCreateAsync(userId, cancellationToken);
        var current = cart.Items.FirstOrDefault(i => i.VariantId == request.VariantId)?.Quantity ?? 0;
        EnsureStock(variant, current + request.Quantity);
        cart.AddItem(request.VariantId, request.Quantity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ToDtoAsync(cart, cancellationToken);
    }

    /// <summary>Sets the quantity of a line already in the cart.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="variantId">Variant id.</param>
    /// <param name="request">New quantity (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated cart.</returns>
    /// <exception cref="NotFoundException">The line is not in the cart or the variant is not purchasable.</exception>
    /// <exception cref="ConflictException">Not enough stock.</exception>
    public async Task<CartDto> UpdateItemAsync(Guid userId, Guid variantId, UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var cart = await carts.GetByUserAsync(userId, cancellationToken);
        if (cart is null || cart.Items.All(i => i.VariantId != variantId))
        {
            throw new NotFoundException("Cart item");
        }

        EnsureStock(await GetPurchasableAsync(variantId, cancellationToken), request.Quantity);
        cart.SetItemQuantity(variantId, request.Quantity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ToDtoAsync(cart, cancellationToken);
    }

    /// <summary>Removes a line; removing a missing line is a no-op.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="variantId">Variant id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated cart.</returns>
    public async Task<CartDto> RemoveItemAsync(Guid userId, Guid variantId, CancellationToken cancellationToken)
    {
        var cart = await carts.GetByUserAsync(userId, cancellationToken);
        if (cart is null)
        {
            return new CartDto([], 0, 0m);
        }

        cart.RemoveItem(variantId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ToDtoAsync(cart, cancellationToken);
    }

    /// <summary>
    /// Merges guest lines: quantities are summed with the server cart and capped at stock (§9) and at the
    /// per-line maximum; unavailable variants are skipped.
    /// </summary>
    /// <param name="userId">Caller.</param>
    /// <param name="request">Guest lines (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The merged cart.</returns>
    public async Task<CartDto> MergeAsync(Guid userId, MergeCartRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var guest = request.Items
            .Where(i => i.Quantity > 0)
            .GroupBy(i => i.VariantId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
        var cart = await GetOrCreateAsync(userId, cancellationToken);
        var snapshots = await catalog.GetVariantSnapshotsAsync(guest.Keys.ToList(), cancellationToken);
        foreach (var (variantId, quantity) in guest)
        {
            if (!snapshots.TryGetValue(variantId, out var variant) || !variant.IsPurchasable || variant.Stock <= 0)
            {
                continue;
            }

            var current = cart.Items.FirstOrDefault(i => i.VariantId == variantId)?.Quantity ?? 0;
            cart.SetItemQuantity(variantId, Math.Min(current + quantity, Math.Min(variant.Stock, Cart.MaxQuantityPerItem)));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ToDtoAsync(cart, cancellationToken);
    }

    private async Task<Cart> GetOrCreateAsync(Guid userId, CancellationToken cancellationToken)
    {
        var cart = await carts.GetByUserAsync(userId, cancellationToken);
        if (cart is null)
        {
            cart = Cart.Create(userId);
            carts.Add(cart);
        }

        return cart;
    }

    private async Task<VariantSnapshot> GetPurchasableAsync(Guid variantId, CancellationToken cancellationToken)
    {
        var snapshots = await catalog.GetVariantSnapshotsAsync([variantId], cancellationToken);
        return snapshots.TryGetValue(variantId, out var variant) && variant.IsPurchasable
            ? variant
            : throw new NotFoundException("Product variant");
    }

    private static void EnsureStock(VariantSnapshot variant, int quantity)
    {
        if (quantity > variant.Stock)
        {
            throw new ConflictException($"Only {variant.Stock} unit(s) of {variant.ProductName} ({variant.Label}) are available.");
        }
    }

    private async Task<CartDto> ToDtoAsync(Cart cart, CancellationToken cancellationToken)
    {
        var snapshots = await catalog.GetVariantSnapshotsAsync(cart.Items.Select(i => i.VariantId).ToList(), cancellationToken);
        var lines = cart.Items
            .Where(i => snapshots.ContainsKey(i.VariantId))
            .Select(i =>
            {
                var v = snapshots[i.VariantId];
                return new CartLineDto(
                    v.VariantId,
                    v.ProductId,
                    v.ProductSlug,
                    v.ProductName,
                    v.Label,
                    v.Sku,
                    v.ImageUrl,
                    v.VendorId,
                    v.VendorName,
                    v.Price,
                    i.Quantity,
                    Money.Round(v.Price * i.Quantity),
                    v.Stock,
                    v.IsPurchasable && v.Stock >= i.Quantity);
            })
            .OrderBy(l => l.VendorName, StringComparer.Ordinal)
            .ThenBy(l => l.ProductName, StringComparer.Ordinal)
            .ToList();
        return new CartDto(lines, lines.Sum(l => l.Quantity), lines.Sum(l => l.LineTotal));
    }
}
