using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.Interfaces;
using PocketStore.Infrastructure.Identity;
using PocketStore.Infrastructure.Persistence;
using PocketStore.Infrastructure.Persistence.Interceptors;
using PocketStore.Infrastructure.Persistence.Seed;
using PocketStore.Infrastructure.Services;

namespace PocketStore.Infrastructure;

/// <summary>
/// Registers infrastructure services (persistence, identity, seeding) in the composition root.
/// </summary>
public static class DependencyInjection
{
    /// <summary>Name of the connection string used by the API.</summary>
    public const string ConnectionStringName = "Default";

    /// <summary>
    /// Adds the database context, ASP.NET Core Identity stores and the database initializer.
    /// </summary>
    /// <param name="services">Service collection.</param>
    /// <param name="configuration">Application configuration.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<AuditInterceptor>();

        services.AddDbContext<PocketStoreDbContext>((provider, options) =>
        {
            // Resolved lazily so hosts and tests can supply the connection string after registration.
            var connectionString = configuration.GetConnectionString(ConnectionStringName);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringName}' is not configured (user-secrets in dev, environment variable in prod).");
            }

            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure())
                .AddInterceptors(provider.GetRequiredService<AuditInterceptor>());
        });

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 10;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<PocketStoreDbContext>();

        services.Configure<SeedOptions>(configuration.GetSection(SeedOptions.SectionName));
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.AddScoped<DatabaseSeeder>();
        services.AddScoped<DatabaseInitializer>();
        return services;
    }

    /// <summary>
    /// Runs <see cref="DatabaseInitializer"/> in its own scope (migrations when enabled, then seed).
    /// </summary>
    /// <param name="services">Root service provider.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the database is ready.</returns>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync(cancellationToken);
    }
}
