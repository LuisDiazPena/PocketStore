namespace PocketStore.Application.DTOs;

/// <summary>Customer registration data.</summary>
/// <param name="Email">Login email (unique).</param>
/// <param name="Password">Password meeting the §6 policy.</param>
/// <param name="FirstName">First name.</param>
/// <param name="LastName">Last name.</param>
public sealed record RegisterRequest(string Email, string Password, string FirstName, string LastName);

/// <summary>Vendor application data: a user account plus a pending store.</summary>
/// <param name="Email">Login email (unique).</param>
/// <param name="Password">Password meeting the §6 policy.</param>
/// <param name="FirstName">First name.</param>
/// <param name="LastName">Last name.</param>
/// <param name="StoreName">Public store name.</param>
/// <param name="StoreDescription">Public store description.</param>
/// <param name="LogoUrl">Optional logo URL on an allowlisted host.</param>
public sealed record RegisterVendorRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string StoreName,
    string StoreDescription,
    string? LogoUrl);

/// <summary>Login credentials.</summary>
/// <param name="Email">Login email.</param>
/// <param name="Password">Password.</param>
public sealed record LoginRequest(string Email, string Password);

/// <summary>The authenticated user as the SPA sees it.</summary>
/// <param name="Id">User id.</param>
/// <param name="Email">Email.</param>
/// <param name="FirstName">First name.</param>
/// <param name="LastName">Last name.</param>
/// <param name="Roles">Role names.</param>
/// <param name="VendorId">The user's vendor id, if any.</param>
/// <param name="VendorStatus">The vendor status, if any.</param>
public sealed record CurrentUserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    IReadOnlyList<string> Roles,
    Guid? VendorId,
    string? VendorStatus);

/// <summary>Result of a login or refresh. The API sends <see cref="RefreshToken"/> only as an HttpOnly cookie.</summary>
/// <param name="AccessToken">Signed JWT.</param>
/// <param name="AccessTokenExpiresAt">Access token expiry (UTC).</param>
/// <param name="RefreshToken">Raw refresh token (never stored server-side).</param>
/// <param name="RefreshTokenExpiresAt">Refresh token expiry (UTC).</param>
/// <param name="User">The authenticated user.</param>
public sealed record AuthResult(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    CurrentUserDto User);
