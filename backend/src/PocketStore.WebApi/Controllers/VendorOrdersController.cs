using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Fulfilment and dashboard for any vendor, so suspended stores can still finish open orders (D-038).</summary>
/// <param name="vendorOrders">Vendor order service.</param>
[ApiController]
[Authorize(Policy = Policies.Vendor)]
[Route("api/vendor")]
public sealed class VendorOrdersController(VendorOrderService vendorOrders) : ControllerBase
{
    /// <summary>Gets the vendor dashboard.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("dashboard")]
    public Task<VendorDashboardDto> Dashboard(CancellationToken cancellationToken) =>
        vendorOrders.GetDashboardAsync(User.GetVendorId(), cancellationToken);

    /// <summary>Lists the vendor's orders.</summary>
    /// <param name="request">Status filter and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of vendor orders.</returns>
    [HttpGet("orders")]
    public Task<PagedResult<VendorPanelOrderDto>> List([FromQuery] VendorOrderListRequest request, CancellationToken cancellationToken) =>
        vendorOrders.ListAsync(User.GetVendorId(), request, cancellationToken);

    /// <summary>Gets one of the vendor's orders.</summary>
    /// <param name="voId">Vendor order id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor order.</returns>
    [HttpGet("orders/{voId:guid}")]
    public Task<VendorPanelOrderDto> Get(Guid voId, CancellationToken cancellationToken) =>
        vendorOrders.GetAsync(User.GetVendorId(), voId, cancellationToken);

    /// <summary>Moves a vendor order to the next status (Preparing, Shipped, Delivered or Cancelled).</summary>
    /// <param name="voId">Vendor order id.</param>
    /// <param name="request">Target status and optional note.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor order.</returns>
    [HttpPost("orders/{voId:guid}/status")]
    public Task<VendorPanelOrderDto> ChangeStatus(Guid voId, ChangeVendorOrderStatusRequest request, CancellationToken cancellationToken) =>
        vendorOrders.ChangeStatusAsync(User.GetVendorId(), User.GetUserId(), voId, request, cancellationToken);
}
