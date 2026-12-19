namespace PocketStore.Domain.Enums;

/// <summary>Who requests a vendor-order status change; transitions are authorized per actor.</summary>
public enum StatusActor
{
    /// <summary>The system itself (e.g. payment capture at checkout).</summary>
    System = 0,

    /// <summary>The customer who placed the order.</summary>
    Customer = 1,

    /// <summary>The vendor that owns the sub-order.</summary>
    Vendor = 2,

    /// <summary>A store administrator.</summary>
    Admin = 3,
}
