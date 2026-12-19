using PocketStore.Domain.Common;
using PocketStore.Domain.Enums;

namespace PocketStore.Domain.Entities;

/// <summary>One entry of a vendor order's status timeline.</summary>
public sealed class VendorOrderStatusChange : Entity
{
    private VendorOrderStatusChange()
    {
    }

    /// <summary>Gets the vendor order id.</summary>
    public Guid VendorOrderId { get; private set; }

    /// <summary>Gets the previous status; <see langword="null"/> for the creation entry.</summary>
    public VendorOrderStatus? From { get; private set; }

    /// <summary>Gets the new status.</summary>
    public VendorOrderStatus To { get; private set; }

    /// <summary>Gets the user who triggered the change.</summary>
    public Guid ChangedByUserId { get; private set; }

    /// <summary>Gets the UTC instant of the change.</summary>
    public DateTime At { get; private set; }

    /// <summary>Gets the optional note.</summary>
    public string? Note { get; private set; }

    internal static VendorOrderStatusChange Create(
        Guid vendorOrderId,
        VendorOrderStatus? from,
        VendorOrderStatus to,
        Guid changedByUserId,
        DateTime at,
        string? note) => new()
    {
        VendorOrderId = vendorOrderId,
        From = from,
        To = to,
        ChangedByUserId = changedByUserId,
        At = at,
        Note = note,
    };
}
