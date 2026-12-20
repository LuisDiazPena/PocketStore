using System.Text;

namespace PocketStore.Infrastructure.Security;

/// <summary>JWT settings (§6). The key comes from user-secrets in dev and environment variables in prod.</summary>
public sealed class JwtOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Jwt";

    /// <summary>The minimum HS256 key size in bytes.</summary>
    public const int MinimumKeyBytes = 32;

    /// <summary>Gets or sets the signing key (at least 32 bytes of UTF-8).</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the token issuer.</summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Gets or sets the token audience.</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>Gets or sets the access token lifetime in minutes.</summary>
    public int AccessTokenMinutes { get; set; } = 15;

    /// <summary>Gets or sets the refresh token lifetime in days.</summary>
    public int RefreshTokenDays { get; set; } = 7;

    /// <summary>Checks that the options are usable.</summary>
    /// <returns><see langword="true"/> if valid.</returns>
    public bool IsValid() =>
        Encoding.UTF8.GetByteCount(Key) >= MinimumKeyBytes
        && !string.IsNullOrWhiteSpace(Issuer)
        && !string.IsNullOrWhiteSpace(Audience)
        && AccessTokenMinutes is > 0 and <= 60
        && RefreshTokenDays is > 0 and <= 30;
}
