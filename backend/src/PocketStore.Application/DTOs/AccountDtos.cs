namespace PocketStore.Application.DTOs;

/// <summary>The caller's profile.</summary>
/// <param name="Id">User id.</param>
/// <param name="Email">Email (read-only).</param>
/// <param name="FirstName">First name.</param>
/// <param name="LastName">Last name.</param>
public sealed record ProfileDto(Guid Id, string Email, string FirstName, string LastName);

/// <summary>Profile changes.</summary>
/// <param name="FirstName">First name.</param>
/// <param name="LastName">Last name.</param>
public sealed record UpdateProfileRequest(string FirstName, string LastName);

/// <summary>Address fields sent by the client.</summary>
/// <param name="FullName">Recipient name.</param>
/// <param name="Phone">Contact phone.</param>
/// <param name="Line1">Street line 1.</param>
/// <param name="Line2">Street line 2.</param>
/// <param name="City">City.</param>
/// <param name="Province">Province.</param>
/// <param name="PostalCode">Postal code.</param>
/// <param name="Country">2-letter ISO country (default DO).</param>
/// <param name="IsDefault">Whether this becomes the default address.</param>
public sealed record AddressRequest(
    string FullName,
    string Phone,
    string Line1,
    string? Line2,
    string City,
    string Province,
    string? PostalCode,
    string? Country,
    bool IsDefault);

/// <summary>An address in the caller's address book.</summary>
/// <param name="Id">Address id.</param>
/// <param name="FullName">Recipient name.</param>
/// <param name="Phone">Contact phone.</param>
/// <param name="Line1">Street line 1.</param>
/// <param name="Line2">Street line 2.</param>
/// <param name="City">City.</param>
/// <param name="Province">Province.</param>
/// <param name="PostalCode">Postal code.</param>
/// <param name="Country">2-letter ISO country.</param>
/// <param name="IsDefault">Whether this is the default address.</param>
public sealed record AddressDto(
    Guid Id,
    string FullName,
    string Phone,
    string Line1,
    string? Line2,
    string City,
    string Province,
    string? PostalCode,
    string Country,
    bool IsDefault);
