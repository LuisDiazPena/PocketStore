using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application;
using PocketStore.Infrastructure;

namespace PocketStore.IntegrationTests;

internal static class TestServices
{
    // Test-only credentials for ephemeral containers; they satisfy the production password policy.
    public const string AdminEmail = "admin@example.com";
    public const string AdminPassword = "Admin-Pass-2026";
    public const string DemoPassword = "Demo-Pass-2026";

    // Test-only signing key; real keys come from user-secrets or environment variables.
    private const string TestJwtKey = "integration-tests-only-signing-key-0123456789";

    public static ServiceProvider Build(
        string connectionString,
        bool withAdminAndDemo = true,
        Action<IServiceCollection>? configure = null)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(Settings(connectionString, withAdminAndDemo)).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddApplication();
        services.AddInfrastructure(configuration);
        configure?.Invoke(services);
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    public static Dictionary<string, string?> Settings(string connectionString, bool withAdminAndDemo = true)
    {
        var settings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:Default"] = connectionString,
            ["Database:MigrateOnStartup"] = "true",
            ["Seed:DemoData"] = withAdminAndDemo.ToString(),
            ["Jwt:Key"] = TestJwtKey,
            ["Jwt:Issuer"] = "PocketStore.Tests",
            ["Jwt:Audience"] = "PocketStore.Tests",
        };
        if (withAdminAndDemo)
        {
            settings["Seed:AdminEmail"] = AdminEmail;
            settings["Seed:AdminPassword"] = AdminPassword;
            settings["Seed:DemoPassword"] = DemoPassword;
        }

        return settings;
    }
}
