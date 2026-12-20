using System.Security.Cryptography;
using PocketStore.Domain.Services;

namespace PocketStore.Application.Common;

/// <summary>Finds a free slug by appending a short random suffix when the natural one is taken.</summary>
public static class UniqueSlug
{
    private const string SuffixAlphabet = "abcdefghjkmnpqrstuvwxyz23456789";
    private const int MaxAttempts = 5;

    /// <summary>Returns <paramref name="source"/> as a slug, or a suffixed variant if it is taken.</summary>
    /// <param name="source">Text to slugify.</param>
    /// <param name="exists">Checks whether a slug is taken.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A slug that was free when checked; the unique index still guards races.</returns>
    /// <exception cref="Exceptions.ConflictException">No free slug was found.</exception>
    public static async Task<string> AllocateAsync(
        string source,
        Func<string, CancellationToken, Task<bool>> exists,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(exists);
        var baseSlug = SlugNormalizer.Normalize(source);
        if (!await exists(baseSlug, cancellationToken))
        {
            return baseSlug;
        }

        // Leave room for "-xxxxx" within the column length.
        var stem = baseSlug.Length > SlugNormalizer.MaxLength - 6 ? baseSlug[..(SlugNormalizer.MaxLength - 6)].TrimEnd('-') : baseSlug;
        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            var candidate = $"{stem}-{RandomNumberGenerator.GetString(SuffixAlphabet, 5)}";
            if (!await exists(candidate, cancellationToken))
            {
                return candidate;
            }
        }

        throw new Exceptions.ConflictException("Could not allocate a unique slug; try a different name.");
    }
}
