using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using PocketStore.Application.Security;
using PocketStore.WebApi.Errors;
using PocketStore.WebApi.Health;
using PocketStore.WebApi.Security;
using PocketStore.WebApi.Validation;

namespace PocketStore.WebApi.Hosting;

/// <summary>Registers the HTTP pipeline services: MVC, errors, CORS, rate limiting, proxy headers, OpenAPI and health.</summary>
public static class ApiServiceCollectionExtensions
{
    /// <summary>Name of the CORS policy for the SPA origins.</summary>
    public const string CorsPolicy = "spa";

    /// <summary>Adds every WebApi service.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">Application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers(o => o.Filters.Add<ValidationFilter>())
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
            ctx.ProblemDetails.Extensions.TryAdd("traceId", System.Diagnostics.Activity.Current?.Id ?? ctx.HttpContext.TraceIdentifier));
        services.AddExceptionHandler<ApiExceptionHandler>();
        services.AddApiSecurity();
        services.AddOpenApi();
        services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");

        AddCors(services, configuration);
        AddForwardedHeaders(services, configuration);
        AddRateLimiting(services, configuration);
        return services;
    }

    private static void AddCors(IServiceCollection services, IConfiguration configuration)
    {
        services.AddCors();
        services.AddOptions<CorsOptions>().Configure(o =>
        {
            var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
            o.AddPolicy(CorsPolicy, p => p
                .WithOrigins(origins)
                .AllowCredentials()
                .WithHeaders("Authorization", "Content-Type", "Accept-Language", RefreshCookie.CsrfHeader, "Idempotency-Key")
                .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE"));
        });
    }

    private static void AddForwardedHeaders(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ForwardedHeadersOptions>().Configure(o =>
        {
            o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            o.ForwardLimit = 1;

            // Only the reverse proxy's network may set client IP/scheme; loopback stays trusted by default.
            foreach (var network in configuration.GetSection("ReverseProxy:KnownNetworks").Get<string[]>() ?? [])
            {
                o.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(network));
            }
        });
    }

    private static void AddRateLimiting(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RateLimitSettings>(configuration.GetSection(RateLimitSettings.SectionName));
        services.AddRateLimiter(_ => { });
        services.AddOptions<RateLimiterOptions>().Configure<IOptions<RateLimitSettings>>((o, settings) =>
        {
            var limits = settings.Value;
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            o.OnRejected = (ctx, _) =>
            {
                ctx.HttpContext.Response.Headers.RetryAfter = "60";
                return ValueTask.CompletedTask;
            };
            o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
                PerMinute("global:" + ClientIp(ctx), limits.GlobalPerMinute));
            o.AddPolicy(RateLimitSettings.AuthPolicy, ctx => PerMinute(ClientIp(ctx), limits.AuthPerMinute));
            o.AddPolicy(RateLimitSettings.CheckoutPolicy, ctx =>
                PerMinute(ctx.User.FindFirstValue(ClaimNames.Subject) ?? ClientIp(ctx), limits.CheckoutPerMinute));
        });
    }

    private static RateLimitPartition<string> PerMinute(string key, int permits) =>
        RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permits,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
        });

    private static string ClientIp(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}
