using PocketStore.Domain.Entities;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Address book persistence.</summary>
public interface IAddressRepository
{
    /// <summary>Lists a user's addresses, default first.</summary>
    /// <param name="userId">Owner.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Tracked addresses.</returns>
    Task<IReadOnlyList<Address>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Gets an address only if it belongs to the user.</summary>
    /// <param name="id">Address id.</param>
    /// <param name="userId">Owner.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked address, or <see langword="null"/>.</returns>
    Task<Address?> GetAsync(Guid id, Guid userId, CancellationToken cancellationToken);

    /// <summary>Tracks a new address.</summary>
    /// <param name="address">The address.</param>
    void Add(Address address);

    /// <summary>Marks an address for deletion.</summary>
    /// <param name="address">The address.</param>
    void Remove(Address address);
}
