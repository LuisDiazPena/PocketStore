using PocketStore.Application.Common;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Enums;

namespace PocketStore.Application.Services;

/// <summary>Vendor panel: own vendor orders, status updates and dashboard. The vendor id always comes from claims.</summary>
public sealed class VendorOrderService(
    VendorAccess access,
    IOrderRepository orders,
    IProductRepository products,
    IMetricsQueries metrics,
    IUnitOfWork unitOfWork,
    IClock clock)
{
    /// <summary>Stock at or below this level counts as low on the dashboard.</summary>
    public const int LowStockThreshold = 5;

    /// <summary>Lists the vendor's orders.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="request">Filter and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of vendor orders.</returns>
    public async Task<PagedResult<VendorPanelOrderDto>> ListAsync(Guid vendorId, VendorOrderListRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await access.GetAsync(vendorId, cancellationToken);
        var (page, pageSize) = Paging.Normalize(request.Page, request.PageSize);
        return await orders.ListForVendorAsync(vendorId, request.Status, page, pageSize, cancellationToken);
    }

    /// <summary>Gets one of the vendor's orders.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="vendorOrderId">Vendor order id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor order.</returns>
    /// <exception cref="NotFoundException">It belongs to another vendor or does not exist.</exception>
    public async Task<VendorPanelOrderDto> GetAsync(Guid vendorId, Guid vendorOrderId, CancellationToken cancellationToken)
    {
        await access.GetAsync(vendorId, cancellationToken);
        return await orders.GetForVendorAsync(vendorOrderId, vendorId, cancellationToken) ?? throw new NotFoundException("Vendor order");
    }

    /// <summary>Moves one of the vendor's orders to a new status; cancellation puts the stock back.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="userId">The vendor user, recorded in the timeline.</param>
    /// <param name="vendorOrderId">Vendor order id.</param>
    /// <param name="request">Target status and note (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated vendor order.</returns>
    /// <exception cref="NotFoundException">It belongs to another vendor or does not exist.</exception>
    /// <exception cref="Domain.Exceptions.InvalidStatusTransitionException">The transition is not allowed.</exception>
    public async Task<VendorPanelOrderDto> ChangeStatusAsync(
        Guid vendorId,
        Guid userId,
        Guid vendorOrderId,
        ChangeVendorOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await access.GetAsync(vendorId, cancellationToken);
        var orderId = await orders.FindOrderIdForVendorAsync(vendorOrderId, vendorId, cancellationToken)
            ?? throw new NotFoundException("Vendor order");
        return await unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var order = await orders.GetForUpdateAsync(orderId, ct) ?? throw new NotFoundException("Vendor order");
                var releases = order.ChangeVendorOrderStatus(vendorOrderId, request.Status, StatusActor.Vendor, userId, clock.UtcNow, request.Note);
                foreach (var release in releases)
                {
                    await products.IncreaseStockAsync(release.VariantId, release.Quantity, ct);
                }

                await unitOfWork.SaveChangesAsync(ct);
                return order.VendorOrders.Single(v => v.Id == vendorOrderId).ToPanelDto(order);
            },
            cancellationToken);
    }

    /// <summary>Builds the vendor dashboard.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The dashboard.</returns>
    public async Task<VendorDashboardDto> GetDashboardAsync(Guid vendorId, CancellationToken cancellationToken)
    {
        var vendor = await access.GetAsync(vendorId, cancellationToken);
        return await metrics.GetVendorDashboardAsync(vendor, LowStockThreshold, cancellationToken);
    }
}
