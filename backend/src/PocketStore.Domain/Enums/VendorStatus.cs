namespace PocketStore.Domain.Enums;

/// <summary>Lifecycle of a vendor application.</summary>
public enum VendorStatus
{
    /// <summary>Application submitted, waiting for an admin decision.</summary>
    Pending = 0,

    /// <summary>Vendor can manage products and sell.</summary>
    Approved = 1,

    /// <summary>Vendor temporarily blocked by an admin; products are hidden.</summary>
    Suspended = 2,

    /// <summary>Application refused by an admin.</summary>
    Rejected = 3,
}
