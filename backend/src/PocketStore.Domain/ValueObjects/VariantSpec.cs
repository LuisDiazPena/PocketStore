namespace PocketStore.Domain.ValueObjects;

/// <summary>Data needed to create a product variant.</summary>
/// <param name="Sku">Stock keeping unit; normalized to upper case.</param>
/// <param name="Size">Optional size option.</param>
/// <param name="Color">Optional color option.</param>
/// <param name="Model">Optional model option.</param>
/// <param name="Price">Unit price in DOP, excluding tax.</param>
/// <param name="Stock">Units in stock.</param>
public sealed record VariantSpec(string Sku, string? Size, string? Color, string? Model, decimal Price, int Stock);
