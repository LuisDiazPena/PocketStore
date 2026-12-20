using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PocketStore.Infrastructure.Persistence;

/// <summary>
/// Lets <c>dotnet ef</c> build the model without the web host or real secrets. Generating migrations never
/// connects; bundles receive the real connection string through <c>--connection</c>.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PocketStoreDbContext>
{
    /// <inheritdoc />
    public PocketStoreDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PocketStoreDbContext>()
            .UseSqlServer("Server=localhost;Database=PocketStore;Integrated Security=false")
            .Options;
        return new PocketStoreDbContext(options);
    }
}
