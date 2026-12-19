namespace PocketStore.Domain.Enums;

/// <summary>Status of a parent order, always derived from its vendor sub-orders.</summary>
public enum OrderStatus
{
    /// <summary>Every sub-order is pending.</summary>
    Pending = 0,

    /// <summary>At least one sub-order is in progress.</summary>
    Processing = 1,

    /// <summary>Every sub-order is terminal and at least one was delivered.</summary>
    Completed = 2,

    /// <summary>Every sub-order was cancelled.</summary>
    Cancelled = 3,
}
