namespace PocketStore.Domain.Enums;

/// <summary>Payment state of a parent order.</summary>
public enum PaymentStatus
{
    /// <summary>Not paid yet.</summary>
    Pending = 0,

    /// <summary>Payment captured.</summary>
    Paid = 1,

    /// <summary>Payment attempt failed.</summary>
    Failed = 2,

    /// <summary>Payment returned after the whole order was cancelled.</summary>
    Refunded = 3,
}
