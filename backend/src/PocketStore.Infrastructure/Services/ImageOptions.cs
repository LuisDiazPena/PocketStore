namespace PocketStore.Infrastructure.Services;

/// <summary>Image URL policy (§7).</summary>
public sealed class ImageOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Images";

    /// <summary>Hosts used when configuration supplies none.</summary>
    public static readonly IReadOnlyList<string> DefaultAllowedHosts = ["images.unsplash.com", "placehold.co"];

    /// <summary>Gets or sets the allowlisted hosts; empty means <see cref="DefaultAllowedHosts"/>.</summary>
    public string[] AllowedHosts { get; set; } = [];
}
