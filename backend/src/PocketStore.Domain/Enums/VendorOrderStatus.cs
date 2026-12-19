namespace PocketStore.Domain.Enums;

/// <summary>Status of the part of an order fulfilled by a single vendor.</summary>
public enum VendorOrderStatus
{
    /// <summary>Created, waiting for payment (card) or preparation (COD).</summary>
    Pending = 0,

    /// <summary>Card payment captured.</summary>
    Paid = 1,

    /// <summary>Vendor is preparing the shipment.</summary>
    Preparing = 2,

    /// <summary>Handed to the carrier.</summary>
    Shipped = 3,

    /// <summary>Received by the customer (terminal).</summary>
    Delivered = 4,

    /// <summary>Cancelled; stock was returned (terminal).</summary>
    Cancelled = 5,
}
