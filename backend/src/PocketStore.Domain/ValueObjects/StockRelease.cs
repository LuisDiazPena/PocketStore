namespace PocketStore.Domain.ValueObjects;

/// <summary>Units of a variant that must be returned to stock after a cancellation.</summary>
/// <param name="VariantId">The variant to restock.</param>
/// <param name="Quantity">Units to add back.</param>
public readonly record struct StockRelease(Guid VariantId, int Quantity);
