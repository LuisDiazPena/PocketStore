namespace PocketStore.WebApi.Security;

/// <summary>The refresh token cookie (§6): HttpOnly, Secure, SameSite=Strict, scoped to <c>/api/auth</c>.</summary>
public static class RefreshCookie
{
    /// <summary>Cookie name.</summary>
    public const string Name = "ps_rt";

    /// <summary>Header the refresh endpoint requires, which cross-site forms cannot send.</summary>
    public const string CsrfHeader = "X-Requested-With";

    /// <summary>Required value of <see cref="CsrfHeader"/>.</summary>
    public const string CsrfHeaderValue = "PocketStore";

    private const string CookiePath = "/api/auth";

    /// <summary>Writes the cookie.</summary>
    /// <param name="response">The HTTP response.</param>
    /// <param name="token">The raw refresh token.</param>
    /// <param name="expiresAt">Token expiry (UTC).</param>
    public static void Append(HttpResponse response, string token, DateTime expiresAt)
    {
        ArgumentNullException.ThrowIfNull(response);
        response.Cookies.Append(Name, token, Options(new DateTimeOffset(expiresAt, TimeSpan.Zero)));
    }

    /// <summary>Expires the cookie in the browser.</summary>
    /// <param name="response">The HTTP response.</param>
    public static void Delete(HttpResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);
        response.Cookies.Delete(Name, Options(null));
    }

    /// <summary>Reads the cookie.</summary>
    /// <param name="request">The HTTP request.</param>
    /// <returns>The raw token, if present.</returns>
    public static string? Read(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.Cookies.TryGetValue(Name, out var value) ? value : null;
    }

    private static CookieOptions Options(DateTimeOffset? expires) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = CookiePath,
        Expires = expires,
        IsEssential = true,
    };
}
