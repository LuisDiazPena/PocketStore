namespace PocketStore.Infrastructure.Persistence.Seed;

/// <summary>
/// Seed configuration bound from the <c>Seed</c> section. Passwords come from user-secrets or environment variables.
/// </summary>
public sealed class SeedOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Seed";

    /// <summary>Gets or sets the admin email; the admin is seeded only when this and <see cref="AdminPassword"/> are set.</summary>
    public string? AdminEmail { get; set; }

    /// <summary>Gets or sets the admin password.</summary>
    public string? AdminPassword { get; set; }

    /// <summary>Gets or sets the password shared by the demo vendor and customer accounts.</summary>
    public string? DemoPassword { get; set; }

    /// <summary>Gets or sets a value indicating whether demo users and products are seeded.</summary>
    public bool DemoData { get; set; }
}
