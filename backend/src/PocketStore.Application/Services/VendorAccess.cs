using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Services;

/// <summary>Resolves the caller's vendor from the claim and checks its current status in the database.</summary>
public sealed class VendorAccess(IVendorRepository vendors)
{
    /// <summary>Gets the vendor, whatever its status.</summary>
    /// <param name="vendorId">Vendor id from the access token claims.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor.</returns>
    /// <exception cref="ForbiddenException">The vendor does not exist.</exception>
    public async Task<Vendor> GetAsync(Guid vendorId, CancellationToken cancellationToken) =>
        await vendors.GetAsync(vendorId, cancellationToken) ?? throw new ForbiddenException("A vendor account is required.");

    /// <summary>Gets the vendor and requires it to be approved, since claims can be up to 15 minutes stale.</summary>
    /// <param name="vendorId">Vendor id from the access token claims.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The approved vendor.</returns>
    /// <exception cref="ForbiddenException">The vendor does not exist or is not approved.</exception>
    public async Task<Vendor> GetApprovedAsync(Guid vendorId, CancellationToken cancellationToken)
    {
        var vendor = await GetAsync(vendorId, cancellationToken);
        return vendor.IsApproved ? vendor : throw new ForbiddenException("Only approved vendors can do this.");
    }
}
