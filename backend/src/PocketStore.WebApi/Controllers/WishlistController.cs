using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>The customer's wishlist.</summary>
/// <param name="wishlist">Wishlist service.</param>
[ApiController]
[Authorize(Policy = Policies.Customer)]
[Route("api/wishlist")]
public sealed class WishlistController(WishlistService wishlist) : ControllerBase
{
    /// <summary>Lists wishlist products.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Product cards.</returns>
    [HttpGet]
    public Task<IReadOnlyList<ProductSummaryDto>> List(CancellationToken cancellationToken) =>
        wishlist.ListAsync(User.GetUserId(), cancellationToken);

    /// <summary>Adds a product (idempotent).</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpPost("{productId:guid}")]
    public async Task<IActionResult> Add(Guid productId, CancellationToken cancellationToken)
    {
        await wishlist.AddAsync(User.GetUserId(), productId, cancellationToken);
        return NoContent();
    }

    /// <summary>Removes a product.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> Remove(Guid productId, CancellationToken cancellationToken)
    {
        await wishlist.RemoveAsync(User.GetUserId(), productId, cancellationToken);
        return NoContent();
    }
}
