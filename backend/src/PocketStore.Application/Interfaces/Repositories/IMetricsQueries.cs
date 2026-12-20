using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Aggregated read models for dashboards.</summary>
public interface IMetricsQueries
{
    /// <summary>Builds the vendor dashboard.</summary>
    /// <param name="vendor">The vendor.</param>
    /// <param name="lowStockThreshold">Stock at or below this counts as low.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The dashboard.</returns>
    Task<VendorDashboardDto> GetVendorDashboardAsync(Vendor vendor, int lowStockThreshold, CancellationToken cancellationToken);

    /// <summary>Builds the admin metrics.</summary>
    /// <param name="topProductCount">How many best sellers to include.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The metrics.</returns>
    Task<AdminMetricsDto> GetAdminMetricsAsync(int topProductCount, CancellationToken cancellationToken);
}
