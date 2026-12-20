namespace PocketStore.Application.Interfaces;

/// <summary>Image storage abstraction (§7). Today only external URLs on allowlisted hosts are accepted.</summary>
public interface IImageStorageService
{
    /// <summary>Uploads an image and returns its public URL.</summary>
    /// <param name="content">Image bytes.</param>
    /// <param name="fileName">Original file name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The public URL.</returns>
    /// <exception cref="NotSupportedException">Uploads are not supported by the current implementation.</exception>
    Task<string> UploadAsync(Stream content, string fileName, CancellationToken cancellationToken);

    /// <summary>Checks a URL without fetching it: absolute https, allowlisted host, at most 2048 characters.</summary>
    /// <param name="url">The URL to check.</param>
    /// <returns><see langword="true"/> if the URL may be stored.</returns>
    bool IsAllowed(string? url);
}
