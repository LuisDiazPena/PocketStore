using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Vendor approval workflow.</summary>
/// <param name="admin">Admin service.</param>
[ApiController]
[Authorize(Policy = Policies.Admin)]
[Route("api/admin/vendors")]
public sealed class AdminVendorsController(AdminService admin) : ControllerBase
{
    /// <summary>Lists vendors, optionally by status.</summary>
    /// <param name="request">Status filter and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of vendors.</returns>
    [HttpGet]
    public Task<PagedResult<AdminVendorDto>> List([FromQuery] VendorListRequest request, CancellationToken cancellationToken) =>
        admin.ListVendorsAsync(request, cancellationToken);

    /// <summary>Approves a pending or suspended vendor.</summary>
    /// <param name="id">Vendor id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor.</returns>
    [HttpPost("{id:guid}/approve")]
    public Task<AdminVendorDto> Approve(Guid id, CancellationToken cancellationToken) =>
        admin.ApproveVendorAsync(id, cancellationToken);

    /// <summary>Suspends an approved vendor.</summary>
    /// <param name="id">Vendor id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor.</returns>
    [HttpPost("{id:guid}/suspend")]
    public Task<AdminVendorDto> Suspend(Guid id, CancellationToken cancellationToken) =>
        admin.SuspendVendorAsync(id, cancellationToken);

    /// <summary>Rejects a pending vendor.</summary>
    /// <param name="id">Vendor id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor.</returns>
    [HttpPost("{id:guid}/reject")]
    public Task<AdminVendorDto> Reject(Guid id, CancellationToken cancellationToken) =>
        admin.RejectVendorAsync(id, cancellationToken);
}
