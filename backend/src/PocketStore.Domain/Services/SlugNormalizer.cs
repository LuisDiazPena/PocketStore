using System.Globalization;
using System.Text;
using PocketStore.Domain.Exceptions;

namespace PocketStore.Domain.Services;

/// <summary>Builds URL-safe slugs: lowercase ASCII letters and digits separated by single hyphens.</summary>
public static class SlugNormalizer
{
    /// <summary>Maximum slug length.</summary>
    public const int MaxLength = 140;

    /// <summary>Normalizes free text into a slug, stripping diacritics (e.g. "Niño Café" → "nino-cafe").</summary>
    /// <param name="value">Text to normalize.</param>
    /// <returns>The slug.</returns>
    /// <exception cref="DomainValidationException">No letters or digits remain.</exception>
    public static string Normalize(string? value)
    {
        var decomposed = (value ?? string.Empty).Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var c in decomposed)
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                builder.Append(c);
            }
            else if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark
                     && builder.Length > 0
                     && builder[^1] != '-')
            {
                builder.Append('-');
            }
        }

        var slug = builder.ToString().TrimEnd('-');
        if (slug.Length > MaxLength)
        {
            slug = slug[..MaxLength].TrimEnd('-');
        }

        return slug.Length == 0 ? throw new DomainValidationException("A slug needs at least one letter or digit.") : slug;
    }
}
