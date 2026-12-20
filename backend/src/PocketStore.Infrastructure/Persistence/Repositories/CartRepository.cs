using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="ICartRepository"/>.</summary>
internal sealed class CartRepository(PocketStoreDbContext db) : ICartRepository
{
    /// <inheritdoc />
    public Task<Cart?> GetByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public void Add(Cart cart) => db.Carts.Add(cart);
}
