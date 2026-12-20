using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Infrastructure;

namespace PocketStore.IntegrationTests;

/// <summary>
/// Builds the infrastructure container the API uses, pointed at a throwaway database.
/// </summary>
internal static class TestServices
{
    // Test-only credentials for ephemeral containers; they satisfy the production password policy.
    public const string AdminEmail = "admin@example.com";
    public const string AdminPassword = "Admin-Pass-2026";
    public const string DemoPassword = "Demo-Pass-2026";

    public static ServiceProvider Build(string connectionString, bool withAdminAndDemo = true)
    {
        var settings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:Default"] = connectionString,
            ["Database:MigrateOnStartup"] = "true",
            ["Seed:DemoData"] = withAdminAndDemo.ToString(),
        };
        if (withAdminAndDemo)
        {
            settings["Seed:AdminEmail"] = AdminEmail;
            settings["Seed:AdminPassword"] = AdminPassword;
            settings["Seed:DemoPassword"] = DemoPassword;
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddInfrastructure(configuration);
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }
}
