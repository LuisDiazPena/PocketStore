using PocketStore.Domain.Common;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Entities;

/// <summary>A catalog product owned by a vendor. Price and stock live only on its variants (always at least one).</summary>
public sealed class Product : Entity
{
    /// <summary>Maximum name length.</summary>
    public const int NameMaxLength = 200;

    /// <summary>Maximum description length.</summary>
    public const int DescriptionMaxLength = 4000;

    /// <summary>Maximum brand length.</summary>
    public const int BrandMaxLength = 100;

    private readonly List<ProductImage> _images = [];
    private readonly List<ProductSpecification> _specifications = [];
    private readonly List<ProductVariant> _variants = [];

    private Product()
    {
        Name = Slug = Description = Brand = string.Empty;
    }

    /// <summary>Gets the owning vendor id.</summary>
    public Guid VendorId { get; private set; }

    /// <summary>Gets the category id.</summary>
    public Guid CategoryId { get; private set; }

    /// <summary>Gets the product name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the unique URL slug.</summary>
    public string Slug { get; private set; }

    /// <summary>Gets the description.</summary>
    public string Description { get; private set; }

    /// <summary>Gets the brand.</summary>
    public string Brand { get; private set; }

    /// <summary>Gets a value indicating whether the product is listed.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Gets the average approved rating (0 until reviews exist).</summary>
    public decimal AverageRating { get; private set; }

    /// <summary>Gets the number of approved reviews.</summary>
    public int ReviewCount { get; private set; }

    /// <summary>Gets the images.</summary>
    public IReadOnlyCollection<ProductImage> Images => _images.AsReadOnly();

    /// <summary>Gets the specifications.</summary>
    public IReadOnlyCollection<ProductSpecification> Specifications => _specifications.AsReadOnly();

    /// <summary>Gets the variants.</summary>
    public IReadOnlyCollection<ProductVariant> Variants => _variants.AsReadOnly();

    /// <summary>Creates an active product with its first variant.</summary>
    /// <param name="vendorId">Owning vendor id (taken from claims, never from the request).</param>
    /// <param name="categoryId">Category id.</param>
    /// <param name="name">Product name.</param>
    /// <param name="description">Description.</param>
    /// <param name="brand">Brand.</param>
    /// <param name="firstVariant">The mandatory first variant.</param>
    /// <param name="slug">Optional slug; derived from the name when omitted.</param>
    /// <returns>The product.</returns>
    public static Product Create(
        Guid vendorId,
        Guid categoryId,
        string name,
        string description,
        string brand,
        VariantSpec firstVariant,
        string? slug = null)
    {
        var product = new Product { VendorId = Guard.NotEmpty(vendorId, nameof(VendorId)), IsActive = true };
        product.UpdateDetails(categoryId, name, description, brand);
        product.Slug = SlugNormalizer.Normalize(string.IsNullOrWhiteSpace(slug) ? product.Name : slug);
        product.AddVariant(firstVariant);
        return product;
    }

    /// <summary>Updates descriptive data; the slug stays stable to keep links valid.</summary>
    /// <param name="categoryId">Category id.</param>
    /// <param name="name">Product name.</param>
    /// <param name="description">Description.</param>
    /// <param name="brand">Brand.</param>
    public void UpdateDetails(Guid categoryId, string name, string description, string brand)
    {
        CategoryId = Guard.NotEmpty(categoryId, nameof(CategoryId));
        Name = Guard.Required(name, nameof(Name), NameMaxLength);
        Description = Guard.Required(description, nameof(Description), DescriptionMaxLength);
        Brand = Guard.Required(brand, nameof(Brand), BrandMaxLength);
    }

    /// <summary>Lists the product.</summary>
    public void Activate() => IsActive = true;

    /// <summary>Unlists the product; ordered products are deactivated instead of deleted.</summary>
    public void Deactivate() => IsActive = false;

    /// <summary>Recomputes the rating summary from every approved review of this product.</summary>
    /// <param name="approvedRatings">Ratings (1–5) of all approved reviews; empty resets the summary to 0.</param>
    /// <exception cref="DomainValidationException">A rating is outside 1–5.</exception>
    public void ApplyApprovedRatings(IReadOnlyCollection<int> approvedRatings)
    {
        ArgumentNullException.ThrowIfNull(approvedRatings);
        if (approvedRatings.Any(r => r is < Review.MinRating or > Review.MaxRating))
        {
            throw new DomainValidationException($"Ratings must be between {Review.MinRating} and {Review.MaxRating}.");
        }

        ReviewCount = approvedRatings.Count;

        // Stored as decimal(3,2); banker's rounding matches the rest of the domain.
        AverageRating = ReviewCount == 0
            ? 0m
            : decimal.Round((decimal)approvedRatings.Sum() / ReviewCount, 2, MidpointRounding.ToEven);
    }

    /// <summary>Adds a variant.</summary>
    /// <param name="spec">Variant data.</param>
    /// <returns>The new variant.</returns>
    /// <exception cref="DomainValidationException">The SKU is already used by this product.</exception>
    public ProductVariant AddVariant(VariantSpec spec)
    {
        var variant = ProductVariant.Create(Id, spec);
        if (_variants.Any(v => v.Sku == variant.Sku))
        {
            throw new DomainValidationException($"SKU {variant.Sku} already exists for this product.");
        }

        _variants.Add(variant);
        return variant;
    }

    /// <summary>Gets a variant of this product.</summary>
    /// <param name="variantId">Variant id.</param>
    /// <returns>The variant.</returns>
    /// <exception cref="DomainException">The variant does not belong to this product.</exception>
    public ProductVariant GetVariant(Guid variantId) =>
        _variants.FirstOrDefault(v => v.Id == variantId) ?? throw new DomainException("Variant not found in this product.");

    /// <summary>Adds an image at the end of the gallery. The first image always becomes the main one.</summary>
    /// <param name="url">Image URL (validated against the host allowlist by the application).</param>
    /// <param name="altText">Alternative text.</param>
    /// <param name="isMain">Whether it becomes the main image.</param>
    /// <returns>The new image.</returns>
    public ProductImage AddImage(string url, string altText, bool isMain = false)
    {
        var image = ProductImage.Create(Id, url, altText, _images.Count);
        _images.Add(image);
        if (isMain || _images.Count == 1)
        {
            SetMainImage(image.Id);
        }

        return image;
    }

    /// <summary>Removes an image, promoting the first remaining one when the main image is removed.</summary>
    /// <param name="imageId">Image id.</param>
    /// <exception cref="DomainException">The image does not belong to this product.</exception>
    public void RemoveImage(Guid imageId)
    {
        var image = GetImage(imageId);
        _images.Remove(image);
        var ordered = _images.OrderBy(i => i.SortOrder).ToList();
        for (var i = 0; i < ordered.Count; i++)
        {
            ordered[i].SetSortOrder(i);
        }

        if (image.IsMain && ordered.Count > 0)
        {
            ordered[0].SetMain(true);
        }
    }

    /// <summary>Marks one image as main and clears the flag on the others.</summary>
    /// <param name="imageId">Image id.</param>
    /// <exception cref="DomainException">The image does not belong to this product.</exception>
    public void SetMainImage(Guid imageId)
    {
        var target = GetImage(imageId);
        foreach (var image in _images)
        {
            image.SetMain(image == target);
        }
    }

    /// <summary>Gets the main image, if any.</summary>
    /// <returns>The main image or <see langword="null"/>.</returns>
    public ProductImage? GetMainImage() => _images.FirstOrDefault(i => i.IsMain);

    /// <summary>Replaces all specifications.</summary>
    /// <param name="specifications">Key/value pairs; keys must be unique (case-insensitive).</param>
    /// <exception cref="DomainValidationException">A key is repeated or a value is invalid.</exception>
    public void ReplaceSpecifications(IEnumerable<KeyValuePair<string, string>> specifications)
    {
        var created = specifications.Select(s => ProductSpecification.Create(Id, s.Key, s.Value)).ToList();
        if (created.Select(s => s.Key).Distinct(StringComparer.OrdinalIgnoreCase).Count() != created.Count)
        {
            throw new DomainValidationException("Specification keys must be unique.");
        }

        _specifications.Clear();
        _specifications.AddRange(created);
    }

    private ProductImage GetImage(Guid imageId) =>
        _images.FirstOrDefault(i => i.Id == imageId) ?? throw new DomainException("Image not found in this product.");
}
