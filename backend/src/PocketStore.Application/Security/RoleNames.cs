namespace PocketStore.Application.Security;

/// <summary>
/// The application roles, shared by seeding, token issuing and authorization policies.
/// </summary>
public static class RoleNames
{
    /// <summary>Marketplace administrator.</summary>
    public const string Admin = "Admin";

    /// <summary>Seller that owns a store.</summary>
    public const string Vendor = "Vendor";

    /// <summary>Buyer.</summary>
    public const string Customer = "Customer";

    /// <summary>
    /// Gets every role, in the order they are seeded.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Admin, Vendor, Customer];
}
