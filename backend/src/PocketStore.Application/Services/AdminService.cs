using PocketStore.Application.Common;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;

namespace PocketStore.Application.Services;

/// <summary>Admin vendor moderation and metrics.</summary>
public sealed class AdminService(IVendorRepository vendors, IMetricsQueries metrics, IUnitOfWork unitOfWork, IClock clock)
{
    /// <summary>How many best sellers the metrics include.</summary>
    public const int TopProductCount = 5;

    /// <summary>Lists vendors.</summary>
    /// <param name="request">Filter and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of vendors.</returns>
    public Task<PagedResult<AdminVendorDto>> ListVendorsAsync(VendorListRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var (page, pageSize) = Paging.Normalize(request.Page, request.PageSize);
        return vendors.ListAsync(request.Status, page, pageSize, cancellationToken);
    }

    /// <summary>Approves a pending or suspended vendor.</summary>
    /// <param name="vendorId">Vendor id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor.</returns>
    /// <exception cref="NotFoundException">Unknown vendor.</exception>
    /// <exception cref="Domain.Exceptions.InvalidStatusTransitionException">Not allowed from the current status.</exception>
    public Task<AdminVendorDto> ApproveVendorAsync(Guid vendorId, CancellationToken cancellationToken) =>
        ChangeVendorAsync(vendorId, v => v.Approve(clock.UtcNow), cancellationToken);

    /// <summary>Suspends an approved vendor; its products disappear from the catalog.</summary>
    /// <param name="vendorId">Vendor id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor.</returns>
    /// <exception cref="NotFoundException">Unknown vendor.</exception>
    /// <exception cref="Domain.Exceptions.InvalidStatusTransitionException">Not allowed from the current status.</exception>
    public Task<AdminVendorDto> SuspendVendorAsync(Guid vendorId, CancellationToken cancellationToken) =>
        ChangeVendorAsync(vendorId, v => v.Suspend(), cancellationToken);

    /// <summary>Rejects a pending vendor.</summary>
    /// <param name="vendorId">Vendor id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor.</returns>
    /// <exception cref="NotFoundException">Unknown vendor.</exception>
    /// <exception cref="Domain.Exceptions.InvalidStatusTransitionException">Not allowed from the current status.</exception>
    public Task<AdminVendorDto> RejectVendorAsync(Guid vendorId, CancellationToken cancellationToken) =>
        ChangeVendorAsync(vendorId, v => v.Reject(), cancellationToken);

    /// <summary>Builds the admin metrics.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The metrics.</returns>
    public Task<AdminMetricsDto> GetMetricsAsync(CancellationToken cancellationToken) =>
        metrics.GetAdminMetricsAsync(TopProductCount, cancellationToken);

    private async Task<AdminVendorDto> ChangeVendorAsync(Guid vendorId, Action<Domain.Entities.Vendor> change, CancellationToken cancellationToken)
    {
        var vendor = await vendors.GetAsync(vendorId, cancellationToken) ?? throw new NotFoundException("Vendor");
        change(vendor);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await vendors.GetAdminViewAsync(vendorId, cancellationToken) ?? throw new NotFoundException("Vendor");
    }
}
