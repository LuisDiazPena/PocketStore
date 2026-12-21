using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Infrastructure.Identity;
using PocketStore.Infrastructure.Persistence;
using PocketStore.Infrastructure.Persistence.Interceptors;
using PocketStore.Infrastructure.Persistence.Repositories;
using PocketStore.Infrastructure.Persistence.Seed;
using PocketStore.Infrastructure.Security;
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
        services.AddSingleton<IInterceptor>(provider => provider.GetRequiredService<AuditInterceptor>());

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
                .AddInterceptors(provider.GetServices<IInterceptor>());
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

        AddRepositories(services);
        AddSecurity(services, configuration);
        return services;
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<ICatalogQueries, CatalogQueries>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<IMetricsQueries, MetricsQueries>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IStoreSettingsRepository, StoreSettingsRepository>();
        services.AddScoped<IVendorRepository, VendorRepository>();
        services.AddScoped<IWishlistRepository, WishlistRepository>();
    }

    private static void AddSecurity(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => o.IsValid(), $"Jwt settings are invalid: Key needs ≥{JwtOptions.MinimumKeyBytes} bytes (user-secrets/env), plus Issuer and Audience.")
            .ValidateOnStart();
        services.Configure<ImageOptions>(configuration.GetSection(ImageOptions.SectionName));
        services.AddSingleton<IJwtService, JwtService>();
        services.AddSingleton<IImageStorageService, ExternalUrlImageStorageService>();
        services.AddScoped<IIdentityService, IdentityService>();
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
