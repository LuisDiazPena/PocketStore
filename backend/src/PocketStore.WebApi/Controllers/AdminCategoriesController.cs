using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Category management; reads use the public <c>GET /api/categories</c> tree.</summary>
/// <param name="categories">Category service.</param>
[ApiController]
[Authorize(Policy = Policies.Admin)]
[Route("api/admin/categories")]
public sealed class AdminCategoriesController(CategoryService categories) : ControllerBase
{
    /// <summary>Creates a category.</summary>
    /// <param name="request">Category data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The category (201).</returns>
    [HttpPost]
    public async Task<ActionResult<CategoryNodeDto>> Create(CategoryRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await categories.CreateAsync(request, cancellationToken));

    /// <summary>Updates a category.</summary>
    /// <param name="id">Category id.</param>
    /// <param name="request">Category data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The category.</returns>
    [HttpPut("{id:guid}")]
    public Task<CategoryNodeDto> Update(Guid id, CategoryRequest request, CancellationToken cancellationToken) =>
        categories.UpdateAsync(id, request, cancellationToken);

    /// <summary>Deletes an empty category.</summary>
    /// <param name="id">Category id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await categories.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
