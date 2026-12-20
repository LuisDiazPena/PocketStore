namespace PocketStore.Infrastructure.Persistence.Seed;

/// <summary>
/// Database startup behavior bound from the <c>Database</c> section.
/// </summary>
public sealed class DatabaseOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Database";

    /// <summary>
    /// Gets or sets a value indicating whether pending migrations are applied at startup. False in production,
    /// where a migrations bundle is used instead.
    /// </summary>
    public bool MigrateOnStartup { get; set; }
}
