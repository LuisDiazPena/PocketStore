using System.Security.Claims;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.Security;

namespace PocketStore.WebApi.Security;

/// <summary>Reads the current user's identifiers from validated access token claims.</summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>Gets the user id from the <c>sub</c> claim.</summary>
    /// <param name="user">The authenticated principal.</param>
    /// <returns>The user id.</returns>
    /// <exception cref="UnauthorizedException">The claim is missing or malformed.</exception>
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Guid.TryParse(user.FindFirstValue(ClaimNames.Subject), out var id)
            ? id
            : throw new UnauthorizedException("The session is invalid or expired.");
    }

    /// <summary>Gets the vendor id from the <c>vendor_id</c> claim.</summary>
    /// <param name="user">The authenticated principal.</param>
    /// <returns>The vendor id.</returns>
    /// <exception cref="ForbiddenException">The user has no vendor store.</exception>
    public static Guid GetVendorId(this ClaimsPrincipal user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Guid.TryParse(user.FindFirstValue(ClaimNames.VendorId), out var id)
            ? id
            : throw new ForbiddenException("A vendor account is required.");
    }
}
