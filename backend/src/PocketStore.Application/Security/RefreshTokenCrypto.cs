using System.Security.Cryptography;
using System.Text;

namespace PocketStore.Application.Security;

/// <summary>Creates and hashes opaque refresh tokens (§6: 32 random bytes, only the SHA-256 hash is stored).</summary>
public static class RefreshTokenCrypto
{
    private const int TokenBytes = 32;

    /// <summary>Generates a new URL-safe random token.</summary>
    /// <returns>The raw token to hand to the client.</returns>
    public static string Generate() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(TokenBytes))
        .TrimEnd('=')
        .Replace('+', '-')
        .Replace('/', '_');

    /// <summary>Hashes a raw token for storage and lookup.</summary>
    /// <param name="rawToken">The raw token.</param>
    /// <returns>The lowercase hex SHA-256 hash (64 characters).</returns>
    public static string Hash(string rawToken) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
}
