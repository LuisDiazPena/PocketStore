namespace PocketStore.WebApi.Contracts;

/// <summary>Outcome of a product delete: ordered products are deactivated instead (§4).</summary>
/// <param name="Deleted"><see langword="true"/> if removed, <see langword="false"/> if only deactivated.</param>
public sealed record DeleteProductResponse(bool Deleted);
