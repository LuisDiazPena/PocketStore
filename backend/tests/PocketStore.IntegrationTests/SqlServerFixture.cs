using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;

[assembly: AssemblyFixture(typeof(PocketStore.IntegrationTests.SqlServerFixture))]

namespace PocketStore.IntegrationTests;

/// <summary>
/// One SQL Server container for the whole test run; each test gets its own database for isolation.
/// </summary>
public sealed class SqlServerFixture : IAsyncLifetime
{
    // Same image as docker-compose.yml so tests exercise the dev engine version.
    private readonly MsSqlContainer _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public string CreateDatabaseConnectionString()
    {
        var builder = new SqlConnectionStringBuilder(_container.GetConnectionString())
        {
            InitialCatalog = $"PocketStore_{Guid.NewGuid():N}",
        };
        return builder.ConnectionString;
    }

    public async ValueTask InitializeAsync() => await _container.StartAsync();

    public async ValueTask DisposeAsync() => await _container.DisposeAsync();
}
