using PocketStore.Domain.Common;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Entities;

/// <summary>A purchasable option of a product (size/color/model) with its own SKU, price and stock.</summary>
public sealed class ProductVariant : Entity
{
    /// <summary>Maximum SKU length.</summary>
    public const int SkuMaxLength = 64;

    /// <summary>Maximum length of each option (size, color, model).</summary>
    public const int OptionMaxLength = 50;

    private ProductVariant()
    {
        Sku = string.Empty;
    }

    /// <summary>Gets the product id.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Gets the globally unique SKU (upper case).</summary>
    public string Sku { get; private set; }

    /// <summary>Gets the size option.</summary>
    public string? Size { get; private set; }

    /// <summary>Gets the color option.</summary>
    public string? Color { get; private set; }

    /// <summary>Gets the model option.</summary>
    public string? Model { get; private set; }

    /// <summary>Gets the unit price in DOP, excluding tax.</summary>
    public decimal Price { get; private set; }

    /// <summary>Gets the units in stock (never negative).</summary>
    public int Stock { get; private set; }

    /// <summary>Gets a value indicating whether the variant can be bought.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Gets the optimistic concurrency token, set by the database.</summary>
    public byte[] RowVersion { get; private set; } = [];

    /// <summary>Updates options and price.</summary>
    /// <param name="size">Size option.</param>
    /// <param name="color">Color option.</param>
    /// <param name="model">Model option.</param>
    /// <param name="price">Unit price in DOP; must be positive.</param>
    public void Update(string? size, string? color, string? model, decimal price)
    {
        Size = Guard.Optional(size, nameof(Size), OptionMaxLength);
        Color = Guard.Optional(color, nameof(Color), OptionMaxLength);
        Model = Guard.Optional(model, nameof(Model), OptionMaxLength);
        Price = Guard.PositiveAmount(price, nameof(Price));
    }

    /// <summary>Sets the absolute stock level.</summary>
    /// <param name="stock">Units in stock; not negative.</param>
    public void SetStock(int stock) => Stock = Guard.NonNegative(stock, nameof(Stock));

    /// <summary>Removes units from stock.</summary>
    /// <param name="quantity">Units to remove; positive.</param>
    /// <exception cref="InsufficientStockException">Not enough units in stock.</exception>
    public void DecreaseStock(int quantity)
    {
        Guard.Positive(quantity, nameof(quantity));
        if (quantity > Stock)
        {
            throw new InsufficientStockException(Sku, quantity, Stock);
        }

        Stock -= quantity;
    }

    /// <summary>Returns units to stock (e.g. after a cancellation).</summary>
    /// <param name="quantity">Units to add; positive.</param>
    public void IncreaseStock(int quantity) => Stock += Guard.Positive(quantity, nameof(quantity));

    /// <summary>Makes the variant purchasable.</summary>
    public void Activate() => IsActive = true;

    /// <summary>Hides the variant; ordered variants are deactivated instead of deleted.</summary>
    public void Deactivate() => IsActive = false;

    /// <summary>Builds the human-readable label of the selected options.</summary>
    /// <returns>Options joined by " / ", or "Default" when the variant has none.</returns>
    public string GetLabel() => BuildLabel(Size, Color, Model);

    /// <summary>Builds a variant label from option values, for read models that do not load the entity.</summary>
    /// <param name="size">Size option.</param>
    /// <param name="color">Color option.</param>
    /// <param name="model">Model option.</param>
    /// <returns>Options joined by " / ", or "Default" when there are none.</returns>
    public static string BuildLabel(string? size, string? color, string? model)
    {
        var parts = new[] { size, color, model }.Where(p => !string.IsNullOrWhiteSpace(p)).ToArray();
        return parts.Length == 0 ? "Default" : string.Join(" / ", parts);
    }

    internal static ProductVariant Create(Guid productId, VariantSpec spec)
    {
        ArgumentNullException.ThrowIfNull(spec);
        var variant = new ProductVariant
        {
            ProductId = productId,
            Sku = Guard.Required(spec.Sku, nameof(Sku), SkuMaxLength).ToUpperInvariant(),
            IsActive = true,
        };
        variant.Update(spec.Size, spec.Color, spec.Model, spec.Price);
        variant.SetStock(spec.Stock);
        return variant;
    }
}
