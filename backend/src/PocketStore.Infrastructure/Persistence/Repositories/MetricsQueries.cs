using Microsoft.EntityFrameworkCore;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IMetricsQueries"/>.</summary>
internal sealed class MetricsQueries(PocketStoreDbContext db, IVendorRepository vendors) : IMetricsQueries
{
    private const int PendingVendorLimit = 20;

    /// <inheritdoc />
    public async Task<VendorDashboardDto> GetVendorDashboardAsync(Vendor vendor, int lowStockThreshold, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(vendor);
        var products = db.Products.AsNoTracking().Where(p => p.VendorId == vendor.Id);
        var productCount = await products.CountAsync(cancellationToken);
        var activeCount = await products.CountAsync(p => p.IsActive, cancellationToken);
        var lowStock = await db.ProductVariants.CountAsync(
            v => v.IsActive && v.Stock <= lowStockThreshold && products.Any(p => p.Id == v.ProductId),
            cancellationToken);
        var vendorOrders = db.VendorOrders.AsNoTracking().Where(v => v.VendorId == vendor.Id);
        var byStatus = await vendorOrders
            .GroupBy(v => v.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var revenue = await vendorOrders.Where(v => v.Status != VendorOrderStatus.Cancelled).SumAsync(v => v.Total, cancellationToken);
        return new VendorDashboardDto(
            vendor.StoreName,
            vendor.Status,
            productCount,
            activeCount,
            lowStock,
            byStatus.OrderBy(s => s.Key).Select(s => new StatusCountDto(s.Key.ToString(), s.Count)).ToList(),
            revenue);
    }

    /// <inheritdoc />
    public async Task<AdminMetricsDto> GetAdminMetricsAsync(int topProductCount, CancellationToken cancellationToken)
    {
        var orders = db.Orders.AsNoTracking();
        var gmv = await orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => o.GrandTotal, cancellationToken);
        var count = await orders.CountAsync(cancellationToken);
        var byStatus = await orders
            .GroupBy(o => o.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var top = await (
                from item in db.OrderItems
                join vendorOrder in db.VendorOrders on item.VendorOrderId equals vendorOrder.Id
                where vendorOrder.Status != VendorOrderStatus.Cancelled
                join variant in db.ProductVariants on item.VariantId equals variant.Id
                join product in db.Products on variant.ProductId equals product.Id
                group item by new { product.Id, product.Name } into g
                select new { g.Key.Id, g.Key.Name, Units = g.Sum(i => i.Quantity), Revenue = g.Sum(i => i.LineTotal) })
            .OrderByDescending(t => t.Units)
            .ThenByDescending(t => t.Revenue)
            .Take(topProductCount)
            .ToListAsync(cancellationToken);
        var pending = await vendors.ListAsync(VendorStatus.Pending, 1, PendingVendorLimit, cancellationToken);
        return new AdminMetricsDto(
            gmv,
            count,
            byStatus.OrderBy(s => s.Key).Select(s => new StatusCountDto(s.Key.ToString(), s.Count)).ToList(),
            top.Select(t => new TopProductDto(t.Id, t.Name, t.Units, t.Revenue)).ToList(),
            pending.Items);
    }
}
