using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>The customer's orders.</summary>
/// <param name="orders">Order service.</param>
[ApiController]
[Authorize(Policy = Policies.Customer)]
[Route("api/orders")]
public sealed class OrdersController(OrderService orders) : ControllerBase
{
    /// <summary>Lists the caller's orders, newest first.</summary>
    /// <param name="request">Paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of orders.</returns>
    [HttpGet("mine")]
    public Task<PagedResult<OrderSummaryDto>> ListMine([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        orders.ListMineAsync(User.GetUserId(), request, cancellationToken);

    /// <summary>Gets one of the caller's orders with its timeline.</summary>
    /// <param name="id">Order id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order.</returns>
    [HttpGet("{id:guid}")]
    public Task<OrderDetailDto> Get(Guid id, CancellationToken cancellationToken) =>
        orders.GetMineAsync(User.GetUserId(), id, cancellationToken);

    /// <summary>Cancels one vendor's part of the order while it is Pending or Paid; stock is restored.</summary>
    /// <param name="id">Order id.</param>
    /// <param name="voId">Vendor order id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated order.</returns>
    [HttpPost("{id:guid}/vendor-orders/{voId:guid}/cancel")]
    public Task<OrderDetailDto> CancelVendorOrder(Guid id, Guid voId, CancellationToken cancellationToken) =>
        orders.CancelVendorOrderAsync(User.GetUserId(), id, voId, cancellationToken);
}
