using PocketStore.Domain.Entities;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Cart persistence.</summary>
public interface ICartRepository
{
    /// <summary>Gets a user's cart with its items.</summary>
    /// <param name="userId">Owner.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked cart, or <see langword="null"/>.</returns>
    Task<Cart?> GetByUserAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Tracks a new cart.</summary>
    /// <param name="cart">The cart.</param>
    void Add(Cart cart);
}
