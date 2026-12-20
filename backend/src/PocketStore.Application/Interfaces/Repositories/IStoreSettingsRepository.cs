using PocketStore.Domain.Entities;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Store settings singleton persistence.</summary>
public interface IStoreSettingsRepository
{
    /// <summary>Gets the tracked settings singleton (seeded in every environment).</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The settings.</returns>
    Task<StoreSettings> GetAsync(CancellationToken cancellationToken);
}
