using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;

namespace PocketStore.WebApi.Controllers;

/// <summary>Public catalog: category tree, product search, product detail and public store settings.</summary>
/// <param name="categories">Category service.</param>
/// <param name="catalog">Catalog service.</param>
/// <param name="settings">Store settings service.</param>
[ApiController]
[AllowAnonymous]
[Route("api")]
public sealed class CatalogController(CategoryService categories, CatalogService catalog, StoreSettingsService settings) : ControllerBase
{
    /// <summary>Gets the category tree.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Root categories with children.</returns>
    [HttpGet("categories")]
    public Task<IReadOnlyList<CategoryNodeDto>> GetCategories(CancellationToken cancellationToken) =>
        categories.GetTreeAsync(cancellationToken);

    /// <summary>Searches products with filters, sort, paging and facets.</summary>
    /// <param name="request">Search parameters from the query string.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of products plus facets.</returns>
    [HttpGet("products")]
    public Task<ProductSearchResult> Search([FromQuery] ProductSearchRequest request, CancellationToken cancellationToken) =>
        catalog.SearchAsync(request, cancellationToken);

    /// <summary>Gets a product page by slug.</summary>
    /// <param name="slug">Product slug.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product detail.</returns>
    [HttpGet("products/{slug}")]
    public Task<ProductDetailDto> GetProduct(string slug, CancellationToken cancellationToken) =>
        catalog.GetBySlugAsync(slug, cancellationToken);

    /// <summary>Gets the public store settings: tax rate, USD rate, shipping fee and free-shipping threshold.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("settings/public")]
    public Task<StoreSettingsDto> GetPublicSettings(CancellationToken cancellationToken) =>
        settings.GetAsync(cancellationToken);
}
