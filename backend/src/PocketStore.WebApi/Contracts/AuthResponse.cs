using PocketStore.Application.DTOs;

namespace PocketStore.WebApi.Contracts;

/// <summary>Login, registration and refresh response. The refresh token travels only in the <c>ps_rt</c> cookie.</summary>
/// <param name="AccessToken">Signed JWT, to keep in memory only.</param>
/// <param name="AccessTokenExpiresAt">Access token expiry (UTC).</param>
/// <param name="User">The authenticated user.</param>
public sealed record AuthResponse(string AccessToken, DateTime AccessTokenExpiresAt, CurrentUserDto User);
