using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Security;

namespace PocketStore.Infrastructure.Security;

/// <summary>Issues HS256 access tokens with the §6 claims: sub, email, role, vendor_id, vendor_status.</summary>
internal sealed class JwtService(IOptions<JwtOptions> options, IClock clock) : IJwtService
{
    private readonly JsonWebTokenHandler _handler = new();

    /// <inheritdoc />
    public TimeSpan RefreshTokenLifetime => TimeSpan.FromDays(options.Value.RefreshTokenDays);

    /// <inheritdoc />
    public AccessToken CreateAccessToken(TokenSubject subject)
    {
        ArgumentNullException.ThrowIfNull(subject);
        var settings = options.Value;
        var now = clock.UtcNow;
        var expires = now.AddMinutes(settings.AccessTokenMinutes);
        var claims = new Dictionary<string, object>
        {
            [ClaimNames.Subject] = subject.UserId.ToString(),
            [ClaimNames.Email] = subject.Email,
            [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N"),
            [ClaimNames.Role] = subject.Roles.ToArray(),
        };
        if (subject.VendorId is { } vendorId)
        {
            claims[ClaimNames.VendorId] = vendorId.ToString();
            claims[ClaimNames.VendorStatus] = subject.VendorStatus ?? string.Empty;
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            Claims = claims,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)), SecurityAlgorithms.HmacSha256),
        };
        return new AccessToken(_handler.CreateToken(descriptor), expires);
    }
}
