using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Mapping;

/// <summary>Manual mappings for catalog types.</summary>
public static class CatalogMappings
{
    /// <summary>Maps a variant.</summary>
    /// <param name="variant">The variant.</param>
    /// <returns>The DTO.</returns>
    public static ProductVariantDto ToDto(this ProductVariant variant) => new(
        variant.Id,
        variant.Sku,
        variant.Size,
        variant.Color,
        variant.Model,
        variant.GetLabel(),
        variant.Price,
        variant.Stock,
        variant.IsActive);

    /// <summary>Maps an image.</summary>
    /// <param name="image">The image.</param>
    /// <returns>The DTO.</returns>
    public static ProductImageDto ToDto(this ProductImage image) =>
        new(image.Id, image.Url, image.AltText, image.SortOrder, image.IsMain);

    /// <summary>Maps a product for the vendor editor.</summary>
    /// <param name="product">The product with children loaded.</param>
    /// <returns>The DTO.</returns>
    public static VendorProductDto ToVendorDto(this Product product) => new(
        product.Id,
        product.Slug,
        product.CategoryId,
        product.Name,
        product.Description,
        product.Brand,
        product.IsActive,
        product.Images.OrderBy(i => i.SortOrder).Select(ToDto).ToList(),
        product.Specifications.Select(s => new ProductSpecificationDto(s.Key, s.Value)).ToList(),
        product.Variants.OrderBy(v => v.Sku, StringComparer.Ordinal).Select(ToDto).ToList());

    /// <summary>Builds the nested tree from a flat list.</summary>
    /// <param name="categories">All categories.</param>
    /// <returns>Root nodes with children, ordered by sort order then name.</returns>
    public static IReadOnlyList<CategoryNodeDto> ToTree(this IReadOnlyCollection<Category> categories)
    {
        var byParent = categories.ToLookup(c => c.ParentId);
        return Build(null);

        List<CategoryNodeDto> Build(Guid? parentId) => byParent[parentId]
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name, StringComparer.Ordinal)
            .Select(c => new CategoryNodeDto(c.Id, c.Name, c.Slug, c.ParentId, c.SortOrder, Build(c.Id)))
            .ToList();
    }

    /// <summary>Collects a category and all of its descendants.</summary>
    /// <param name="categories">All categories.</param>
    /// <param name="rootId">The category to start from.</param>
    /// <returns>The ids, empty if the category does not exist.</returns>
    public static IReadOnlyList<Guid> DescendantIds(this IReadOnlyCollection<Category> categories, Guid rootId)
    {
        if (categories.All(c => c.Id != rootId))
        {
            return [];
        }

        var byParent = categories.ToLookup(c => c.ParentId);
        var result = new List<Guid>();
        var pending = new Stack<Guid>([rootId]);
        while (pending.TryPop(out var id))
        {
            result.Add(id);
            foreach (var child in byParent[id])
            {
                pending.Push(child.Id);
            }
        }

        return result;
    }
}
