using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Product reviews: public approved list and verified-buyer reviews.</summary>
/// <param name="reviews">Review service.</param>
[ApiController]
[Route("api/products/{productId:guid}/reviews")]
public sealed class ReviewsController(ReviewService reviews) : ControllerBase
{
    /// <summary>Lists the approved reviews of a product, newest first.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="request">Paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of reviews.</returns>
    [HttpGet]
    [AllowAnonymous]
    public Task<PagedResult<ReviewDto>> List(Guid productId, [FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        reviews.ListApprovedAsync(productId, request, cancellationToken);

    /// <summary>Tells whether the caller is a verified buyer who has not reviewed the product yet.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The eligibility.</returns>
    [HttpGet("eligibility")]
    [Authorize(Policy = Policies.Customer)]
    public Task<ReviewEligibilityDto> Eligibility(Guid productId, CancellationToken cancellationToken) =>
        reviews.GetEligibilityAsync(User.GetUserId(), productId, cancellationToken);

    /// <summary>Creates a pending review (verified buyers only, one per product).</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="request">Review data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The pending review.</returns>
    [HttpPost]
    [Authorize(Policy = Policies.Customer)]
    public async Task<ActionResult<ReviewDto>> Create(Guid productId, CreateReviewRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await reviews.CreateAsync(User.GetUserId(), productId, request, cancellationToken));
}
