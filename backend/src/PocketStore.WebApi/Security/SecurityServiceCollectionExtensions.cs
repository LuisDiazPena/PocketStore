using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PocketStore.Application.Security;
using PocketStore.Domain.Enums;
using PocketStore.Infrastructure.Security;

namespace PocketStore.WebApi.Security;

/// <summary>Registers JWT bearer validation and the authorization policies.</summary>
public static class SecurityServiceCollectionExtensions
{
    /// <summary>Adds authentication (JWT bearer, §6) and authorization with an authenticated-by-default fallback.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddApiSecurity(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // Bound lazily from the validated JwtOptions so tests and hosts can supply the key after registration.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                var settings = jwt.Value;
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = ClaimNames.Subject,
                    RoleClaimType = ClaimNames.Role,
                };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Policies.Admin, p => p.RequireRole(RoleNames.Admin))
            .AddPolicy(Policies.Customer, p => p.RequireRole(RoleNames.Customer))
            .AddPolicy(Policies.Vendor, p => p.RequireRole(RoleNames.Vendor).RequireClaim(ClaimNames.VendorId))
            .AddPolicy(Policies.ApprovedVendor, p => p
                .RequireRole(RoleNames.Vendor)
                .RequireClaim(ClaimNames.VendorId)
                .RequireClaim(ClaimNames.VendorStatus, nameof(VendorStatus.Approved)));
        return services;
    }
}
