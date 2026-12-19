using PocketStore.Domain.Enums;

namespace PocketStore.Domain.Services;

/// <summary>Derives the parent order status from its vendor sub-orders (SPEC §5).</summary>
public static class OrderStatusPolicy
{
    /// <summary>Computes the parent status.</summary>
    /// <param name="vendorOrderStatuses">Statuses of every sub-order; at least one.</param>
    /// <returns>The derived parent status.</returns>
    /// <exception cref="ArgumentException">The collection is empty.</exception>
    public static OrderStatus Derive(IReadOnlyCollection<VendorOrderStatus> vendorOrderStatuses)
    {
        ArgumentNullException.ThrowIfNull(vendorOrderStatuses);
        if (vendorOrderStatuses.Count == 0)
        {
            throw new ArgumentException("An order needs at least one vendor order.", nameof(vendorOrderStatuses));
        }

        if (vendorOrderStatuses.All(s => s == VendorOrderStatus.Cancelled))
        {
            return OrderStatus.Cancelled;
        }

        if (vendorOrderStatuses.All(IsTerminal) && vendorOrderStatuses.Any(s => s == VendorOrderStatus.Delivered))
        {
            return OrderStatus.Completed;
        }

        return vendorOrderStatuses.All(s => s == VendorOrderStatus.Pending) ? OrderStatus.Pending : OrderStatus.Processing;
    }

    /// <summary>Determines whether a sub-order status is final.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for Delivered and Cancelled.</returns>
    public static bool IsTerminal(VendorOrderStatus status) =>
        status is VendorOrderStatus.Delivered or VendorOrderStatus.Cancelled;
}
