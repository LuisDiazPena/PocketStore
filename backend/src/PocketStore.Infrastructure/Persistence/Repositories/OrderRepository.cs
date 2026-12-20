using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IOrderRepository"/>.</summary>
internal sealed class OrderRepository(PocketStoreDbContext db) : IOrderRepository
{
    /// <inheritdoc />
    public Task<Order?> FindByIdempotencyKeyAsync(Guid customerId, string idempotencyKey, CancellationToken cancellationToken) =>
        WithGraph().FirstOrDefaultAsync(o => o.CustomerId == customerId && o.IdempotencyKey == idempotencyKey, cancellationToken);

    /// <inheritdoc />
    public Task<Order?> GetForCustomerAsync(Guid orderId, Guid customerId, CancellationToken cancellationToken) =>
        WithGraph().FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == customerId, cancellationToken);

    /// <inheritdoc />
    public async Task<Order?> GetForUpdateAsync(Guid orderId, CancellationToken cancellationToken)
    {
        // A no-op UPDATE takes an exclusive row lock held until commit, serializing writers of this order.
        var locked = await db.Orders
            .Where(o => o.Id == orderId)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, o => o.Status), cancellationToken);
        return locked == 0 ? null : await WithGraph().FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<Guid?> FindOrderIdForVendorAsync(Guid vendorOrderId, Guid vendorId, CancellationToken cancellationToken) =>
        db.VendorOrders
            .Where(v => v.Id == vendorOrderId && v.VendorId == vendorId)
            .Select(v => (Guid?)v.OrderId)
            .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<PagedResult<OrderSummaryDto>> ListForCustomerAsync(Guid customerId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var mine = db.Orders.AsNoTracking().Where(o => o.CustomerId == customerId);
        var total = await mine.CountAsync(cancellationToken);
        var items = await mine
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderSummaryDto(
                o.Id,
                o.OrderNumber,
                o.CreatedAt,
                o.Status,
                o.PaymentStatus,
                o.GrandTotal,
                o.DisplayCurrency,
                o.UsdToDopRateSnapshot,
                o.VendorOrders.SelectMany(v => v.Items).Sum(i => i.Quantity)))
            .ToListAsync(cancellationToken);
        return new PagedResult<OrderSummaryDto>(items, page, pageSize, total);
    }

    /// <inheritdoc />
    public async Task<PagedResult<VendorPanelOrderDto>> ListForVendorAsync(
        Guid vendorId,
        VendorOrderStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var mine = db.VendorOrders.AsNoTracking().Where(v => v.VendorId == vendorId && (status == null || v.Status == status));
        var total = await mine.CountAsync(cancellationToken);
        var vendorOrders = await mine
            .Include(v => v.Items)
            .Include(v => v.StatusHistory)
            .OrderByDescending(v => v.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        var items = await ToPanelAsync(vendorOrders, cancellationToken);
        return new PagedResult<VendorPanelOrderDto>(items, page, pageSize, total);
    }

    /// <inheritdoc />
    public async Task<VendorPanelOrderDto?> GetForVendorAsync(Guid vendorOrderId, Guid vendorId, CancellationToken cancellationToken)
    {
        var vendorOrder = await db.VendorOrders
            .AsNoTracking()
            .Include(v => v.Items)
            .Include(v => v.StatusHistory)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.Id == vendorOrderId && v.VendorId == vendorId, cancellationToken);
        return vendorOrder is null ? null : (await ToPanelAsync([vendorOrder], cancellationToken))[0];
    }

    /// <inheritdoc />
    public void Add(Order order) => db.Orders.Add(order);

    private IQueryable<Order> WithGraph() => db.Orders
        .Include(o => o.VendorOrders).ThenInclude(v => v.Items)
        .Include(o => o.VendorOrders).ThenInclude(v => v.StatusHistory)
        .AsSplitQuery();

    private async Task<List<VendorPanelOrderDto>> ToPanelAsync(List<VendorOrder> vendorOrders, CancellationToken cancellationToken)
    {
        var orderIds = vendorOrders.Select(v => v.OrderId).Distinct().ToList();
        var parents = await db.Orders.AsNoTracking().Where(o => orderIds.Contains(o.Id)).ToDictionaryAsync(o => o.Id, cancellationToken);
        return vendorOrders.Select(v => v.ToPanelDto(parents[v.OrderId])).ToList();
    }
}
