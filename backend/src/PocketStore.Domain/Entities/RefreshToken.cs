using PocketStore.Domain.Common;

namespace PocketStore.Domain.Entities;

/// <summary>A rotating refresh token. Only its SHA-256 hash is stored; tokens of one login share a family.</summary>
public sealed class RefreshToken : Entity
{
    /// <summary>Length of a hex-encoded SHA-256 hash.</summary>
    public const int HashLength = 64;

    /// <summary>Maximum length of the client IP (IPv6 text form).</summary>
    public const int IpMaxLength = 45;

    private RefreshToken()
    {
        TokenHash = string.Empty;
    }

    /// <summary>Gets the owner user id.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Gets the SHA-256 hash of the token.</summary>
    public string TokenHash { get; private set; }

    /// <summary>Gets the family shared by every token rotated from the same login.</summary>
    public Guid FamilyId { get; private set; }

    /// <summary>Gets the UTC expiration instant.</summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>Gets the UTC instant the token was revoked, if it was.</summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>Gets the hash of the token that replaced this one on rotation.</summary>
    public string? ReplacedByHash { get; private set; }

    /// <summary>Gets the IP address that requested the token.</summary>
    public string? CreatedByIp { get; private set; }

    /// <summary>Issues a token record.</summary>
    /// <param name="userId">Owner user id.</param>
    /// <param name="tokenHash">SHA-256 hash of the raw token.</param>
    /// <param name="familyId">Token family.</param>
    /// <param name="expiresAt">UTC expiration instant.</param>
    /// <param name="createdByIp">Requesting IP address.</param>
    /// <returns>The token record.</returns>
    public static RefreshToken Issue(Guid userId, string tokenHash, Guid familyId, DateTime expiresAt, string? createdByIp) => new()
    {
        UserId = Guard.NotEmpty(userId, nameof(UserId)),
        TokenHash = Guard.Required(tokenHash, nameof(TokenHash), HashLength),
        FamilyId = Guard.NotEmpty(familyId, nameof(FamilyId)),
        ExpiresAt = expiresAt,
        CreatedByIp = Guard.Optional(createdByIp, nameof(CreatedByIp), IpMaxLength),
    };

    /// <summary>Determines whether the token can still be exchanged.</summary>
    /// <param name="utcNow">Current UTC instant.</param>
    /// <returns><see langword="true"/> when not revoked and not expired.</returns>
    public bool IsActive(DateTime utcNow) => RevokedAt is null && utcNow < ExpiresAt;

    /// <summary>Revokes the token; revoking an already revoked token keeps the first revocation.</summary>
    /// <param name="utcNow">Current UTC instant.</param>
    /// <param name="replacedByHash">Hash of the successor token on rotation.</param>
    public void Revoke(DateTime utcNow, string? replacedByHash = null)
    {
        if (RevokedAt is not null)
        {
            return;
        }

        RevokedAt = utcNow;
        ReplacedByHash = Guard.Optional(replacedByHash, nameof(ReplacedByHash), HashLength);
    }
}
