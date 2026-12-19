namespace PocketStore.Domain.ValueObjects;

/// <summary>Catalog data copied onto an order item so the order stays readable after catalog edits.</summary>
/// <param name="ProductName">Product name at purchase time.</param>
/// <param name="VariantLabel">Human-readable variant options (e.g. "M / Red").</param>
/// <param name="Sku">Variant SKU.</param>
/// <param name="ImageUrl">Main product image URL.</param>
public sealed record OrderItemSnapshot(string ProductName, string VariantLabel, string Sku, string ImageUrl);
