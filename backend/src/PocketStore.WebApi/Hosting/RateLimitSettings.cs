namespace PocketStore.WebApi.Hosting;

/// <summary>Rate limits per minute (§6). Configurable so load tests can raise them; defaults match the spec.</summary>
public sealed class RateLimitSettings
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "RateLimits";

    /// <summary>Policy name for auth endpoints (per IP).</summary>
    public const string AuthPolicy = "auth";

    /// <summary>Policy name for placing orders (per user).</summary>
    public const string CheckoutPolicy = "checkout";

    /// <summary>Gets or sets requests per minute per IP across the API.</summary>
    public int GlobalPerMinute { get; set; } = 100;

    /// <summary>Gets or sets auth requests per minute per IP.</summary>
    public int AuthPerMinute { get; set; } = 5;

    /// <summary>Gets or sets order placements per minute per user.</summary>
    public int CheckoutPerMinute { get; set; } = 10;
}
