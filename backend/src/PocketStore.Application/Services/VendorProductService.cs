using PocketStore.Application.Common;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Entities;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Application.Services;

/// <summary>
/// Vendor product management. Only approved vendors may use it, the vendor id always comes from claims, and
/// products of other vendors are reported as not found.
/// </summary>
public sealed class VendorProductService(
    VendorAccess access,
    IProductRepository products,
    ICategoryRepository categories,
    IImageStorageService images,
    IUnitOfWork unitOfWork)
{
    /// <summary>Lists the vendor's products.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="request">Paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of products.</returns>
    public async Task<PagedResult<VendorProductSummaryDto>> ListAsync(Guid vendorId, PageRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await access.GetApprovedAsync(vendorId, cancellationToken);
        var (page, pageSize) = Paging.Normalize(request.Page, request.PageSize);
        return await products.ListOwnedAsync(vendorId, page, pageSize, cancellationToken);
    }

    /// <summary>Gets one of the vendor's products for editing.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor.</exception>
    public async Task<VendorProductDto> GetAsync(Guid vendorId, Guid productId, CancellationToken cancellationToken) =>
        (await LoadOwnedAsync(vendorId, productId, cancellationToken)).ToVendorDto();

    /// <summary>Creates a product with its first variant, images and specifications.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="request">Product data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The new product.</returns>
    /// <exception cref="RequestValidationException">Unknown category or disallowed image URL.</exception>
    /// <exception cref="ConflictException">The SKU is taken.</exception>
    public async Task<VendorProductDto> CreateAsync(Guid vendorId, CreateProductRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await access.GetApprovedAsync(vendorId, cancellationToken);
        await EnsureCategoryAsync(request.CategoryId, cancellationToken);
        await EnsureSkuFreeAsync(request.FirstVariant.Sku, cancellationToken);
        var imageRequests = request.Images ?? [];
        foreach (var image in imageRequests)
        {
            EnsureImageAllowed(image.Url);
        }

        var slug = await UniqueSlug.AllocateAsync(request.Name, products.SlugExistsAsync, cancellationToken);
        var product = Product.Create(vendorId, request.CategoryId, request.Name, request.Description, request.Brand, ToSpec(request.FirstVariant), slug);
        foreach (var image in imageRequests)
        {
            product.AddImage(image.Url.Trim(), image.AltText, image.IsMain);
        }

        product.ReplaceSpecifications((request.Specifications ?? []).Select(s => KeyValuePair.Create(s.Key, s.Value)));
        products.Add(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return product.ToVendorDto();
    }

    /// <summary>Updates details and listing state of one of the vendor's products. The slug never changes (D-012).</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="request">Product data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated product.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor.</exception>
    public async Task<VendorProductDto> UpdateAsync(Guid vendorId, Guid productId, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var product = await LoadOwnedAsync(vendorId, productId, cancellationToken);
        if (product.CategoryId != request.CategoryId)
        {
            await EnsureCategoryAsync(request.CategoryId, cancellationToken);
        }

        product.UpdateDetails(request.CategoryId, request.Name, request.Description, request.Brand);
        if (request.IsActive)
        {
            product.Activate();
        }
        else
        {
            product.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return product.ToVendorDto();
    }

    /// <summary>Deletes a never-ordered product; an ordered product is deactivated instead (§4).</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="true"/> if deleted, <see langword="false"/> if only deactivated.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor.</exception>
    public async Task<bool> DeleteAsync(Guid vendorId, Guid productId, CancellationToken cancellationToken)
    {
        await access.GetApprovedAsync(vendorId, cancellationToken);
        return await unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var product = await products.GetOwnedAsync(productId, vendorId, ct) ?? throw new NotFoundException("Product");
                if (await products.HasOrdersAsync(productId, ct))
                {
                    product.Deactivate();
                    await unitOfWork.SaveChangesAsync(ct);
                    return false;
                }

                await products.RemoveAsync(product, ct);
                await unitOfWork.SaveChangesAsync(ct);
                return true;
            },
            cancellationToken);
    }

    /// <summary>Adds a variant to one of the vendor's products.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="request">Variant data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The new variant.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor.</exception>
    /// <exception cref="ConflictException">The SKU is taken.</exception>
    public async Task<ProductVariantDto> AddVariantAsync(Guid vendorId, Guid productId, VariantRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var product = await LoadOwnedAsync(vendorId, productId, cancellationToken);
        await EnsureSkuFreeAsync(request.Sku, cancellationToken);
        var variant = product.AddVariant(ToSpec(request));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return variant.ToDto();
    }

    /// <summary>Updates options, price and state of one of the vendor's variants.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="variantId">Variant id.</param>
    /// <param name="request">Variant data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated variant.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor.</exception>
    public async Task<ProductVariantDto> UpdateVariantAsync(Guid vendorId, Guid variantId, UpdateVariantRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var variant = (await LoadOwnedByVariantAsync(vendorId, variantId, cancellationToken)).GetVariant(variantId);
        variant.Update(request.Size, request.Color, request.Model, request.Price);
        if (request.IsActive)
        {
            variant.Activate();
        }
        else
        {
            variant.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return variant.ToDto();
    }

    /// <summary>Sets the stock of one of the vendor's variants. A concurrent checkout makes this fail with 409 (row version).</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="variantId">Variant id.</param>
    /// <param name="request">New stock (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated variant.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor.</exception>
    public async Task<ProductVariantDto> UpdateStockAsync(Guid vendorId, Guid variantId, UpdateStockRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var variant = (await LoadOwnedByVariantAsync(vendorId, variantId, cancellationToken)).GetVariant(variantId);
        variant.SetStock(request.Stock);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return variant.ToDto();
    }

    /// <summary>Adds an image (URL on an allowlisted host; never fetched) to one of the vendor's products.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="request">Image data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The new image.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor.</exception>
    /// <exception cref="RequestValidationException">The URL is not allowed.</exception>
    public async Task<ProductImageDto> AddImageAsync(Guid vendorId, Guid productId, ProductImageRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureImageAllowed(request.Url);
        var product = await LoadOwnedAsync(vendorId, productId, cancellationToken);
        var image = product.AddImage(request.Url.Trim(), request.AltText, request.IsMain);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return image.ToDto();
    }

    /// <summary>Removes an image from one of the vendor's products.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="imageId">Image id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated product.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor or unknown image.</exception>
    public async Task<VendorProductDto> RemoveImageAsync(Guid vendorId, Guid productId, Guid imageId, CancellationToken cancellationToken)
    {
        var product = await LoadOwnedAsync(vendorId, productId, cancellationToken);
        EnsureImage(product, imageId);
        product.RemoveImage(imageId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return product.ToVendorDto();
    }

    /// <summary>Makes an image the main one.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="imageId">Image id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated product.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor or unknown image.</exception>
    public async Task<VendorProductDto> SetMainImageAsync(Guid vendorId, Guid productId, Guid imageId, CancellationToken cancellationToken)
    {
        var product = await LoadOwnedAsync(vendorId, productId, cancellationToken);
        EnsureImage(product, imageId);
        product.SetMainImage(imageId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return product.ToVendorDto();
    }

    /// <summary>Replaces all specifications of one of the vendor's products.</summary>
    /// <param name="vendorId">Vendor from claims.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="request">Specifications (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated product.</returns>
    /// <exception cref="NotFoundException">Not owned by the vendor.</exception>
    public async Task<VendorProductDto> ReplaceSpecificationsAsync(
        Guid vendorId,
        Guid productId,
        ReplaceSpecificationsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var product = await LoadOwnedAsync(vendorId, productId, cancellationToken);
        product.ReplaceSpecifications(request.Specifications.Select(s => KeyValuePair.Create(s.Key, s.Value)));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return product.ToVendorDto();
    }

    private async Task<Product> LoadOwnedAsync(Guid vendorId, Guid productId, CancellationToken cancellationToken)
    {
        await access.GetApprovedAsync(vendorId, cancellationToken);
        return await products.GetOwnedAsync(productId, vendorId, cancellationToken) ?? throw new NotFoundException("Product");
    }

    private async Task<Product> LoadOwnedByVariantAsync(Guid vendorId, Guid variantId, CancellationToken cancellationToken)
    {
        await access.GetApprovedAsync(vendorId, cancellationToken);
        return await products.GetOwnedByVariantAsync(variantId, vendorId, cancellationToken) ?? throw new NotFoundException("Product variant");
    }

    private async Task EnsureCategoryAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        if (!await categories.ExistsAsync(categoryId, cancellationToken))
        {
            throw new RequestValidationException(nameof(CreateProductRequest.CategoryId), "The category does not exist.");
        }
    }

    private async Task EnsureSkuFreeAsync(string sku, CancellationToken cancellationToken)
    {
        if (await products.SkuExistsAsync(sku.Trim().ToUpperInvariant(), cancellationToken))
        {
            throw new ConflictException($"SKU {sku.Trim().ToUpperInvariant()} is already in use.");
        }
    }

    private void EnsureImageAllowed(string url)
    {
        if (!images.IsAllowed(url))
        {
            throw new RequestValidationException("url", "Image URLs must be https on an allowed host (images.unsplash.com, placehold.co).");
        }
    }

    private static void EnsureImage(Product product, Guid imageId)
    {
        if (product.Images.All(i => i.Id != imageId))
        {
            throw new NotFoundException("Image");
        }
    }

    private static VariantSpec ToSpec(VariantRequest request) =>
        new(request.Sku, request.Size, request.Color, request.Model, request.Price, request.Stock);
}
