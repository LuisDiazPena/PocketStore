using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace PocketStore.Infrastructure.Persistence.Seed;

/// <summary>
/// Prepares the database at startup: applies migrations when enabled, then runs the idempotent seeder.
/// </summary>
/// <param name="db">Database context.</param>
/// <param name="seeder">Seeder.</param>
/// <param name="options">Database startup options.</param>
/// <param name="logger">Logger.</param>
public sealed class DatabaseInitializer(
    PocketStoreDbContext db,
    DatabaseSeeder seeder,
    IOptions<DatabaseOptions> options,
    ILogger<DatabaseInitializer> logger)
{
    /// <summary>
    /// Migrates (if <see cref="DatabaseOptions.MigrateOnStartup"/>) and seeds the database.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the database is ready.</returns>
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        if (options.Value.MigrateOnStartup)
        {
            logger.LogInformation("Applying pending migrations.");
            await db.Database.MigrateAsync(cancellationToken);
        }

        await seeder.SeedAsync(cancellationToken);
    }
}
