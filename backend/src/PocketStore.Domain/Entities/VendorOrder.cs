using PocketStore.Domain.Common;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Entities;

/// <summary>The part of an order fulfilled by one vendor, with its own status and history. Changed only through <see cref="Order"/>.</summary>
public sealed class VendorOrder : Entity
{
    /// <summary>Maximum status note length.</summary>
    public const int NoteMaxLength = 500;

    private readonly List<OrderItem> _items = [];
    private readonly List<VendorOrderStatusChange> _statusHistory = [];

    private VendorOrder()
    {
    }

    /// <summary>Gets the parent order id.</summary>
    public Guid OrderId { get; private set; }

    /// <summary>Gets the vendor id.</summary>
    public Guid VendorId { get; private set; }

    /// <summary>Gets the current status.</summary>
    public VendorOrderStatus Status { get; private set; }

    /// <summary>Gets the sum of line totals.</summary>
    public decimal Subtotal { get; private set; }

    /// <summary>Gets the allocated share of the order discount.</summary>
    public decimal DiscountAllocated { get; private set; }

    /// <summary>Gets the shipping fee.</summary>
    public decimal Shipping { get; private set; }

    /// <summary>Gets the tax.</summary>
    public decimal Tax { get; private set; }

    /// <summary>Gets subtotal − discount + shipping + tax.</summary>
    public decimal Total { get; private set; }

    /// <summary>Gets the purchased lines.</summary>
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    /// <summary>Gets the status history, oldest first.</summary>
    public IReadOnlyCollection<VendorOrderStatusChange> StatusHistory => _statusHistory.AsReadOnly();

    internal static VendorOrder Create(
        Guid orderId,
        VendorPriceQuote quote,
        IReadOnlyDictionary<Guid, OrderItemSnapshot> snapshots,
        Guid createdByUserId,
        DateTime utcNow)
    {
        var vendorOrder = new VendorOrder
        {
            OrderId = orderId,
            VendorId = Guard.NotEmpty(quote.VendorId, nameof(VendorId)),
            Status = VendorOrderStatus.Pending,
            Subtotal = quote.Subtotal,
            DiscountAllocated = quote.DiscountAllocated,
            Shipping = quote.Shipping,
            Tax = quote.Tax,
            Total = quote.Total,
        };

        foreach (var line in quote.Lines)
        {
            var snapshot = snapshots.TryGetValue(line.VariantId, out var found)
                ? found
                : throw new DomainValidationException($"Missing catalog snapshot for variant {line.VariantId}.");
            vendorOrder._items.Add(OrderItem.Create(vendorOrder.Id, line, snapshot));
        }

        vendorOrder._statusHistory.Add(
            VendorOrderStatusChange.Create(vendorOrder.Id, null, VendorOrderStatus.Pending, createdByUserId, utcNow, null));
        return vendorOrder;
    }

    internal IReadOnlyList<StockRelease> ChangeStatus(
        VendorOrderStatus target,
        StatusActor actor,
        Guid changedByUserId,
        PaymentMethod paymentMethod,
        DateTime utcNow,
        string? note)
    {
        VendorOrderTransitions.EnsureAllowed(Status, target, actor, paymentMethod);
        _statusHistory.Add(VendorOrderStatusChange.Create(
            Id,
            Status,
            target,
            Guard.NotEmpty(changedByUserId, nameof(changedByUserId)),
            utcNow,
            Guard.Optional(note, nameof(note), NoteMaxLength)));
        Status = target;

        // Cancellation is only reachable before shipping, so the goods are still in the warehouse.
        return target == VendorOrderStatus.Cancelled
            ? _items.Select(i => new StockRelease(i.VariantId, i.Quantity)).ToList()
            : [];
    }
}
