using Microsoft.Extensions.Options;
using PocketStore.Application.Interfaces;

namespace PocketStore.Infrastructure.Services;

/// <summary>Accepts external image URLs on allowlisted hosts. It never fetches them, which rules out SSRF.</summary>
internal sealed class ExternalUrlImageStorageService(IOptions<ImageOptions> options) : IImageStorageService
{
    private const int MaxUrlLength = 2048;

    private readonly HashSet<string> _allowedHosts = new(
        options.Value.AllowedHosts.Length > 0 ? options.Value.AllowedHosts : ImageOptions.DefaultAllowedHosts,
        StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public Task<string> UploadAsync(Stream content, string fileName, CancellationToken cancellationToken) =>
        throw new NotSupportedException("Uploads are not supported yet; use an image URL on an allowed host.");

    /// <inheritdoc />
    public bool IsAllowed(string? url)
    {
        if (string.IsNullOrWhiteSpace(url) || url.Length > MaxUrlLength)
        {
            return false;
        }

        return Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
               && uri.Scheme == Uri.UriSchemeHttps
               && uri.IsDefaultPort
               && string.IsNullOrEmpty(uri.UserInfo)
               && _allowedHosts.Contains(uri.Host);
    }
}
