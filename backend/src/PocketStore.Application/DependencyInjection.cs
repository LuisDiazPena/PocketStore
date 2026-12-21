using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.Services;

namespace PocketStore.Application;

/// <summary>Registers application services and validators.</summary>
public static class DependencyInjection
{
    /// <summary>Adds the application layer.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: false);
        services.AddScoped<AuthService>();
        services.AddScoped<AccountService>();
        services.AddScoped<CategoryService>();
        services.AddScoped<CatalogService>();
        services.AddScoped<CartService>();
        services.AddScoped<WishlistService>();
        services.AddScoped<CheckoutService>();
        services.AddScoped<OrderService>();
        services.AddScoped<VendorAccess>();
        services.AddScoped<VendorProductService>();
        services.AddScoped<VendorOrderService>();
        services.AddScoped<AdminService>();
        services.AddScoped<CouponService>();
        services.AddScoped<StoreSettingsService>();
        services.AddScoped<ReviewService>();
        services.AddScoped<ReviewModerationService>();
        return services;
    }
}
