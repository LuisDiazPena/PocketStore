using PocketStore.Domain.Common;

namespace PocketStore.Domain.Entities;

/// <summary>A key/value technical specification of a product (e.g. "Weight" = "1.2 kg").</summary>
public sealed class ProductSpecification : Entity
{
    /// <summary>Maximum key length.</summary>
    public const int KeyMaxLength = 100;

    /// <summary>Maximum value length.</summary>
    public const int ValueMaxLength = 500;

    private ProductSpecification()
    {
        Key = Value = string.Empty;
    }

    /// <summary>Gets the product id.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Gets the specification name.</summary>
    public string Key { get; private set; }

    /// <summary>Gets the specification value.</summary>
    public string Value { get; private set; }

    internal static ProductSpecification Create(Guid productId, string key, string value) => new()
    {
        ProductId = productId,
        Key = Guard.Required(key, nameof(Key), KeyMaxLength),
        Value = Guard.Required(value, nameof(Value), ValueMaxLength),
    };
}
