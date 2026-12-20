namespace PocketStore.Application.Interfaces;

/// <summary>Claims that go into an access token (§6).</summary>
/// <param name="UserId">Subject (<c>sub</c>).</param>
/// <param name="Email">Email.</param>
/// <param name="Roles">Roles.</param>
/// <param name="VendorId">Vendor id, for vendors.</param>
/// <param name="VendorStatus">Vendor status, for vendors.</param>
public sealed record TokenSubject(Guid UserId, string Email, IReadOnlyList<string> Roles, Guid? VendorId, string? VendorStatus);

/// <summary>A signed access token.</summary>
/// <param name="Token">The compact JWT.</param>
/// <param name="ExpiresAt">Expiry (UTC).</param>
public sealed record AccessToken(string Token, DateTime ExpiresAt);

/// <summary>Issues JWT access tokens and exposes token lifetimes.</summary>
public interface IJwtService
{
    /// <summary>Gets how long refresh tokens live.</summary>
    TimeSpan RefreshTokenLifetime { get; }

    /// <summary>Creates a signed HS256 access token.</summary>
    /// <param name="subject">The claims to include.</param>
    /// <returns>The token and its expiry.</returns>
    AccessToken CreateAccessToken(TokenSubject subject);
}
