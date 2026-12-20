using PocketStore.Application.Common;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Application.Services;

/// <summary>The customer's order history, detail and sub-order cancellation.</summary>
public sealed class OrderService(
    IOrderRepository orders,
    IVendorRepository vendors,
    IProductRepository products,
    IUnitOfWork unitOfWork,
    IClock clock)
{
    /// <summary>Lists the caller's orders, newest first.</summary>
    /// <param name="customerId">Caller.</param>
    /// <param name="request">Paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of summaries.</returns>
    public Task<PagedResult<OrderSummaryDto>> ListMineAsync(Guid customerId, PageRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var (page, pageSize) = Paging.Normalize(request.Page, request.PageSize);
        return orders.ListForCustomerAsync(customerId, page, pageSize, cancellationToken);
    }

    /// <summary>Gets one of the caller's orders.</summary>
    /// <param name="customerId">Caller.</param>
    /// <param name="orderId">Order id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order detail.</returns>
    /// <exception cref="NotFoundException">The order does not belong to the caller.</exception>
    public async Task<OrderDetailDto> GetMineAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orders.GetForCustomerAsync(orderId, customerId, cancellationToken) ?? throw new NotFoundException("Order");
        return await ToDetailAsync(order, cancellationToken);
    }

    /// <summary>Cancels one of the caller's vendor orders while it is Pending or Paid and puts the stock back.</summary>
    /// <param name="customerId">Caller.</param>
    /// <param name="orderId">Order id.</param>
    /// <param name="vendorOrderId">Vendor order id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated order.</returns>
    /// <exception cref="NotFoundException">The order or vendor order does not belong to the caller.</exception>
    /// <exception cref="Domain.Exceptions.InvalidStatusTransitionException">The vendor order can no longer be cancelled by the customer.</exception>
    public async Task<OrderDetailDto> CancelVendorOrderAsync(Guid customerId, Guid orderId, Guid vendorOrderId, CancellationToken cancellationToken)
    {
        var order = await unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var order = await orders.GetForUpdateAsync(orderId, ct);
                if (order is null || order.CustomerId != customerId || order.VendorOrders.All(v => v.Id != vendorOrderId))
                {
                    throw new NotFoundException("Order");
                }

                var releases = order.ChangeVendorOrderStatus(vendorOrderId, VendorOrderStatus.Cancelled, StatusActor.Customer, customerId, clock.UtcNow);
                foreach (var release in releases)
                {
                    await products.IncreaseStockAsync(release.VariantId, release.Quantity, ct);
                }

                await unitOfWork.SaveChangesAsync(ct);
                return order;
            },
            cancellationToken);
        return await ToDetailAsync(order, cancellationToken);
    }

    private async Task<OrderDetailDto> ToDetailAsync(Order order, CancellationToken cancellationToken)
    {
        var names = await vendors.GetNamesAsync(order.VendorOrders.Select(v => v.VendorId).ToList(), cancellationToken);
        return order.ToDetailDto(names);
    }
}
