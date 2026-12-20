using Microsoft.Extensions.Diagnostics.HealthChecks;
using PocketStore.Infrastructure.Persistence;

namespace PocketStore.WebApi.Health;

/// <summary>Reports unhealthy when the database cannot be reached.</summary>
/// <param name="db">The database context.</param>
public sealed class DatabaseHealthCheck(PocketStoreDbContext db) : IHealthCheck
{
    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default) =>
        await db.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Database unreachable.");
}
