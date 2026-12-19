namespace PocketStore.Domain.ValueObjects;

/// <summary>A variant and quantity pair, used to merge a guest cart into a server cart.</summary>
/// <param name="VariantId">The product variant.</param>
/// <param name="Quantity">The requested quantity.</param>
public readonly record struct CartLine(Guid VariantId, int Quantity);
