namespace PocketStore.Application.Security;

/// <summary>
/// Access token claim types (§6), shared by token issuing and API authorization so both sides agree.
/// </summary>
public static class ClaimNames
{
    /// <summary>The user id (JWT <c>sub</c>).</summary>
    public const string Subject = "sub";

    /// <summary>The user's email.</summary>
    public const string Email = "email";

    /// <summary>A role name; repeated when the user has several roles.</summary>
    public const string Role = "role";

    /// <summary>The vendor id, only for vendor users.</summary>
    public const string VendorId = "vendor_id";

    /// <summary>The vendor status at issue time, only for vendor users.</summary>
    public const string VendorStatus = "vendor_status";
}
