namespace PocketStore.Domain.Exceptions;

/// <summary>Raised when a variant does not have enough stock for the requested quantity.</summary>
public sealed class InsufficientStockException : DomainException
{
    /// <summary>Initializes a new instance for the given variant.</summary>
    /// <param name="sku">The SKU of the variant.</param>
    /// <param name="requested">The requested quantity.</param>
    /// <param name="available">The quantity in stock.</param>
    public InsufficientStockException(string sku, int requested, int available)
        : base($"Insufficient stock for {sku}: requested {requested}, available {available}.")
    {
        Sku = sku;
        Requested = requested;
        Available = available;
    }

    /// <summary>Gets the SKU of the variant.</summary>
    public string Sku { get; }

    /// <summary>Gets the requested quantity.</summary>
    public int Requested { get; }

    /// <summary>Gets the quantity in stock.</summary>
    public int Available { get; }
}
