using PocketStore.Domain.Common;

namespace PocketStore.Domain.Entities;

/// <summary>An image of a product gallery, referenced by an external allowlisted URL.</summary>
public sealed class ProductImage : Entity
{
    /// <summary>Maximum URL length.</summary>
    public const int UrlMaxLength = 2048;

    /// <summary>Maximum alternative text length.</summary>
    public const int AltTextMaxLength = 200;

    private ProductImage()
    {
        Url = AltText = string.Empty;
    }

    /// <summary>Gets the product id.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Gets the image URL.</summary>
    public string Url { get; private set; }

    /// <summary>Gets the alternative text.</summary>
    public string AltText { get; private set; }

    /// <summary>Gets the gallery position.</summary>
    public int SortOrder { get; private set; }

    /// <summary>Gets a value indicating whether this is the main image.</summary>
    public bool IsMain { get; private set; }

    internal static ProductImage Create(Guid productId, string url, string altText, int sortOrder) => new()
    {
        ProductId = productId,
        Url = Guard.Required(url, nameof(Url), UrlMaxLength),
        AltText = Guard.Required(altText, nameof(AltText), AltTextMaxLength),
        SortOrder = sortOrder,
    };

    internal void SetMain(bool isMain) => IsMain = isMain;

    internal void SetSortOrder(int sortOrder) => SortOrder = sortOrder;
}
