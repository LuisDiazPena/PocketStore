using PocketStore.Domain.Entities;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Refresh token persistence with atomic rotation.</summary>
public interface IRefreshTokenRepository
{
    /// <summary>Finds a token by its SHA-256 hash (untracked).</summary>
    /// <param name="tokenHash">Hex hash.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The token, or <see langword="null"/>.</returns>
    Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken cancellationToken);

    /// <summary>Tracks a new token.</summary>
    /// <param name="token">The token.</param>
    void Add(RefreshToken token);

    /// <summary>Revokes a token only if it is not revoked yet, so two concurrent refreshes cannot both win.</summary>
    /// <param name="tokenId">Token id.</param>
    /// <param name="utcNow">Revocation time.</param>
    /// <param name="replacedByHash">Hash of the successor, if rotating.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="false"/> if it was already revoked.</returns>
    Task<bool> TryRevokeAsync(Guid tokenId, DateTime utcNow, string? replacedByHash, CancellationToken cancellationToken);

    /// <summary>Revokes every still-active token of a family.</summary>
    /// <param name="familyId">Family id.</param>
    /// <param name="utcNow">Revocation time.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when updated.</returns>
    Task RevokeFamilyAsync(Guid familyId, DateTime utcNow, CancellationToken cancellationToken);
}
