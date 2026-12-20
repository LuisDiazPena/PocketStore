namespace PocketStore.WebApi.Security;

/// <summary>Authorization policy names (§6).</summary>
public static class Policies
{
    /// <summary>Marketplace administrators.</summary>
    public const string Admin = "Admin";

    /// <summary>Buyers: cart, wishlist, checkout and orders.</summary>
    public const string Customer = "Customer";

    /// <summary>Any vendor user with a store, whatever its status (fulfilment, dashboard).</summary>
    public const string Vendor = "Vendor";

    /// <summary>Vendors whose store is approved (catalog management).</summary>
    public const string ApprovedVendor = "ApprovedVendor";
}
