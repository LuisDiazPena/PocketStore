using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IRefreshTokenRepository"/>; revocations are single conditional UPDATEs.</summary>
internal sealed class RefreshTokenRepository(PocketStoreDbContext db) : IRefreshTokenRepository
{
    /// <inheritdoc />
    public Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        db.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    /// <inheritdoc />
    public void Add(RefreshToken token) => db.RefreshTokens.Add(token);

    /// <inheritdoc />
    public async Task<bool> TryRevokeAsync(Guid tokenId, DateTime utcNow, string? replacedByHash, CancellationToken cancellationToken) =>
        await db.RefreshTokens
            .Where(t => t.Id == tokenId && t.RevokedAt == null)
            .ExecuteUpdateAsync(
                s => s.SetProperty(t => t.RevokedAt, utcNow).SetProperty(t => t.ReplacedByHash, replacedByHash),
                cancellationToken) == 1;

    /// <inheritdoc />
    public Task RevokeFamilyAsync(Guid familyId, DateTime utcNow, CancellationToken cancellationToken) =>
        db.RefreshTokens
            .Where(t => t.FamilyId == familyId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, utcNow), cancellationToken);
}
