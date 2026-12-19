using PocketStore.Domain.Services;
using PocketStore.Domain.Common;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Entities;

/// <summary>A purchased line with catalog snapshots, so it stays accurate after catalog edits.</summary>
public sealed class OrderItem : Entity
{
    private OrderItem()
    {
        ProductNameSnapshot = VariantLabelSnapshot = SkuSnapshot = ImageUrlSnapshot = string.Empty;
    }

    /// <summary>Gets the vendor order id.</summary>
    public Guid VendorOrderId { get; private set; }

    /// <summary>Gets the purchased variant id.</summary>
    public Guid VariantId { get; private set; }

    /// <summary>Gets the product name at purchase time.</summary>
    public string ProductNameSnapshot { get; private set; }

    /// <summary>Gets the variant label at purchase time.</summary>
    public string VariantLabelSnapshot { get; private set; }

    /// <summary>Gets the SKU at purchase time.</summary>
    public string SkuSnapshot { get; private set; }

    /// <summary>Gets the main image URL at purchase time.</summary>
    public string ImageUrlSnapshot { get; private set; }

    /// <summary>Gets the unit price charged.</summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>Gets the units purchased.</summary>
    public int Quantity { get; private set; }

    /// <summary>Gets the rounded unit price × quantity.</summary>
    public decimal LineTotal { get; private set; }

    internal static OrderItem Create(Guid vendorOrderId, PricedLine line, OrderItemSnapshot snapshot) => new()
    {
        VendorOrderId = vendorOrderId,
        VariantId = line.VariantId,
        ProductNameSnapshot = Guard.Required(snapshot.ProductName, nameof(ProductNameSnapshot), Product.NameMaxLength),
        VariantLabelSnapshot = Guard.Required(snapshot.VariantLabel, nameof(VariantLabelSnapshot), 160),
        SkuSnapshot = Guard.Required(snapshot.Sku, nameof(SkuSnapshot), ProductVariant.SkuMaxLength),
        ImageUrlSnapshot = Guard.Required(snapshot.ImageUrl, nameof(ImageUrlSnapshot), ProductImage.UrlMaxLength),
        UnitPrice = line.UnitPrice,
        Quantity = line.Quantity,
        LineTotal = line.LineTotal,
    };
}
