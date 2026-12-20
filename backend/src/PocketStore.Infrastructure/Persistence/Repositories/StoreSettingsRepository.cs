using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IStoreSettingsRepository"/>.</summary>
internal sealed class StoreSettingsRepository(PocketStoreDbContext db) : IStoreSettingsRepository
{
    /// <inheritdoc />
    public Task<StoreSettings> GetAsync(CancellationToken cancellationToken) =>
        db.StoreSettings.SingleAsync(s => s.Id == StoreSettings.SingletonId, cancellationToken);
}
