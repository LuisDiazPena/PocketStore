using System.Globalization;
using System.Security.Cryptography;

namespace PocketStore.Domain.Services;

/// <summary>Generates order numbers with the format <c>PS-YYYYMMDD-XXXXXX</c>.</summary>
public static class OrderNumberGenerator
{
    // Excludes 0/O and 1/I so numbers read unambiguously over the phone.
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    /// <summary>Generates a new order number; uniqueness is enforced by a database index.</summary>
    /// <param name="utcNow">Current UTC instant; its date becomes the middle segment.</param>
    /// <returns>The order number.</returns>
    public static string Generate(DateTime utcNow) =>
        $"PS-{utcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{RandomNumberGenerator.GetString(Alphabet, 6)}";
}
