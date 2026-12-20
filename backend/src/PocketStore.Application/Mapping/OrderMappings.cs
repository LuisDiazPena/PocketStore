using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Mapping;

/// <summary>Manual mappings for orders.</summary>
public static class OrderMappings
{
    /// <summary>Maps an order with its vendor orders to the customer detail DTO.</summary>
    /// <param name="order">The order with vendor orders, items and history loaded.</param>
    /// <param name="vendorNames">Store names by vendor id.</param>
    /// <returns>The DTO.</returns>
    public static OrderDetailDto ToDetailDto(this Order order, IReadOnlyDictionary<Guid, string> vendorNames) => new(
        order.Id,
        order.OrderNumber,
        order.CreatedAt,
        order.Status,
        order.PaymentMethod,
        order.PaymentStatus,
        order.CardBrand,
        order.CardLast4,
        order.ShippingAddress.ToDto(),
        order.CouponCode,
        new AmountsDto(order.Subtotal, order.DiscountTotal, order.ShippingTotal, order.TaxTotal, order.GrandTotal),
        order.DisplayCurrency,
        order.UsdToDopRateSnapshot,
        order.TaxRateSnapshot,
        order.VendorOrders
            .OrderBy(v => vendorNames.GetValueOrDefault(v.VendorId), StringComparer.Ordinal)
            .Select(v => v.ToDto(vendorNames.GetValueOrDefault(v.VendorId) ?? string.Empty))
            .ToList());

    /// <summary>Maps a vendor order for the customer view.</summary>
    /// <param name="vendorOrder">The vendor order.</param>
    /// <param name="vendorName">Store name.</param>
    /// <returns>The DTO.</returns>
    public static VendorOrderDto ToDto(this VendorOrder vendorOrder, string vendorName) => new(
        vendorOrder.Id,
        vendorOrder.VendorId,
        vendorName,
        vendorOrder.Status,
        vendorOrder.ToAmounts(),
        vendorOrder.Items.Select(ToDto).ToList(),
        vendorOrder.ToHistory());

    /// <summary>Maps a vendor order for the vendor panel.</summary>
    /// <param name="vendorOrder">The vendor order with items and history.</param>
    /// <param name="order">Its parent order.</param>
    /// <returns>The DTO.</returns>
    public static VendorPanelOrderDto ToPanelDto(this VendorOrder vendorOrder, Order order) => new(
        vendorOrder.Id,
        order.Id,
        order.OrderNumber,
        order.CreatedAt,
        vendorOrder.Status,
        order.PaymentMethod,
        vendorOrder.ToAmounts(),
        order.ShippingAddress.ToDto(),
        vendorOrder.Items.Select(ToDto).ToList(),
        vendorOrder.ToHistory());

    /// <summary>Maps an order line snapshot.</summary>
    /// <param name="item">The line.</param>
    /// <returns>The DTO.</returns>
    public static OrderItemDto ToDto(this OrderItem item) => new(
        item.Id,
        item.VariantId,
        item.ProductNameSnapshot,
        item.VariantLabelSnapshot,
        item.SkuSnapshot,
        item.ImageUrlSnapshot,
        item.UnitPrice,
        item.Quantity,
        item.LineTotal);

    private static AmountsDto ToAmounts(this VendorOrder vendorOrder) =>
        new(vendorOrder.Subtotal, vendorOrder.DiscountAllocated, vendorOrder.Shipping, vendorOrder.Tax, vendorOrder.Total);

    private static List<StatusChangeDto> ToHistory(this VendorOrder vendorOrder) => vendorOrder.StatusHistory
        .OrderBy(c => c.At)
        .ThenBy(c => c.To)
        .Select(c => new StatusChangeDto(c.From, c.To, c.At, c.Note))
        .ToList();
}
