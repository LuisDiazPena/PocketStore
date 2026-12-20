using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Contracts;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Catalog management for approved vendors; ownership is enforced in the service (404 otherwise).</summary>
/// <param name="products">Vendor product service.</param>
[ApiController]
[Authorize(Policy = Policies.ApprovedVendor)]
[Route("api/vendor")]
public sealed class VendorProductsController(VendorProductService products) : ControllerBase
{
    /// <summary>Lists the vendor's products.</summary>
    /// <param name="request">Paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of products.</returns>
    [HttpGet("products")]
    public Task<PagedResult<VendorProductSummaryDto>> List([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        products.ListAsync(User.GetVendorId(), request, cancellationToken);

    /// <summary>Gets one of the vendor's products.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product.</returns>
    [HttpGet("products/{id:guid}")]
    public Task<VendorProductDto> Get(Guid id, CancellationToken cancellationToken) =>
        products.GetAsync(User.GetVendorId(), id, cancellationToken);

    /// <summary>Creates a product with its first variant.</summary>
    /// <param name="request">Product data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product (201).</returns>
    [HttpPost("products")]
    public async Task<ActionResult<VendorProductDto>> Create(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await products.CreateAsync(User.GetVendorId(), request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    /// <summary>Updates product details.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="request">Product data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product.</returns>
    [HttpPut("products/{id:guid}")]
    public Task<VendorProductDto> Update(Guid id, UpdateProductRequest request, CancellationToken cancellationToken) =>
        products.UpdateAsync(User.GetVendorId(), id, request, cancellationToken);

    /// <summary>Deletes a product, or deactivates it if it was ever ordered.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Whether it was deleted or only deactivated.</returns>
    [HttpDelete("products/{id:guid}")]
    public async Task<DeleteProductResponse> Delete(Guid id, CancellationToken cancellationToken) =>
        new(await products.DeleteAsync(User.GetVendorId(), id, cancellationToken));

    /// <summary>Adds a variant.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="request">Variant data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The variant (201).</returns>
    [HttpPost("products/{id:guid}/variants")]
    public async Task<ActionResult<ProductVariantDto>> AddVariant(Guid id, VariantRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await products.AddVariantAsync(User.GetVendorId(), id, request, cancellationToken));

    /// <summary>Updates a variant.</summary>
    /// <param name="id">Variant id.</param>
    /// <param name="request">Variant data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The variant.</returns>
    [HttpPut("variants/{id:guid}")]
    public Task<ProductVariantDto> UpdateVariant(Guid id, UpdateVariantRequest request, CancellationToken cancellationToken) =>
        products.UpdateVariantAsync(User.GetVendorId(), id, request, cancellationToken);

    /// <summary>Sets a variant's stock.</summary>
    /// <param name="id">Variant id.</param>
    /// <param name="request">New stock.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The variant.</returns>
    [HttpPatch("variants/{id:guid}/stock")]
    public Task<ProductVariantDto> UpdateStock(Guid id, UpdateStockRequest request, CancellationToken cancellationToken) =>
        products.UpdateStockAsync(User.GetVendorId(), id, request, cancellationToken);

    /// <summary>Adds an image by URL (allowlisted hosts only, never fetched).</summary>
    /// <param name="id">Product id.</param>
    /// <param name="request">Image data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The image (201).</returns>
    [HttpPost("products/{id:guid}/images")]
    public async Task<ActionResult<ProductImageDto>> AddImage(Guid id, ProductImageRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await products.AddImageAsync(User.GetVendorId(), id, request, cancellationToken));

    /// <summary>Removes an image.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="imageId">Image id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product.</returns>
    [HttpDelete("products/{id:guid}/images/{imageId:guid}")]
    public Task<VendorProductDto> RemoveImage(Guid id, Guid imageId, CancellationToken cancellationToken) =>
        products.RemoveImageAsync(User.GetVendorId(), id, imageId, cancellationToken);

    /// <summary>Makes an image the main one.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="imageId">Image id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product.</returns>
    [HttpPut("products/{id:guid}/images/{imageId:guid}/main")]
    public Task<VendorProductDto> SetMainImage(Guid id, Guid imageId, CancellationToken cancellationToken) =>
        products.SetMainImageAsync(User.GetVendorId(), id, imageId, cancellationToken);

    /// <summary>Replaces all specifications.</summary>
    /// <param name="id">Product id.</param>
    /// <param name="request">Specifications.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product.</returns>
    [HttpPut("products/{id:guid}/specifications")]
    public Task<VendorProductDto> ReplaceSpecifications(Guid id, ReplaceSpecificationsRequest request, CancellationToken cancellationToken) =>
        products.ReplaceSpecificationsAsync(User.GetVendorId(), id, request, cancellationToken);
}
