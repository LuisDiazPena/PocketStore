using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IAddressRepository"/>.</summary>
internal sealed class AddressRepository(PocketStoreDbContext db) : IAddressRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Address>> ListByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await db.Addresses
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Address?> GetAsync(Guid id, Guid userId, CancellationToken cancellationToken) =>
        db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public void Add(Address address) => db.Addresses.Add(address);

    /// <inheritdoc />
    public void Remove(Address address) => db.Addresses.Remove(address);
}
