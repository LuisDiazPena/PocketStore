using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Review moderation.</summary>
/// <param name="moderation">Review moderation service.</param>
[ApiController]
[Authorize(Policy = Policies.Admin)]
[Route("api/admin/reviews")]
public sealed class AdminReviewsController(ReviewModerationService moderation) : ControllerBase
{
    /// <summary>Lists reviews, optionally by status, oldest first.</summary>
    /// <param name="request">Status filter and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of reviews.</returns>
    [HttpGet]
    public Task<PagedResult<AdminReviewDto>> List([FromQuery] ReviewListRequest request, CancellationToken cancellationToken) =>
        moderation.ListAsync(request, cancellationToken);

    /// <summary>Approves a pending review and recomputes the product rating.</summary>
    /// <param name="id">Review id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The review.</returns>
    [HttpPost("{id:guid}/approve")]
    public Task<AdminReviewDto> Approve(Guid id, CancellationToken cancellationToken) =>
        moderation.ApproveAsync(id, cancellationToken);

    /// <summary>Rejects a pending review.</summary>
    /// <param name="id">Review id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The review.</returns>
    [HttpPost("{id:guid}/reject")]
    public Task<AdminReviewDto> Reject(Guid id, CancellationToken cancellationToken) =>
        moderation.RejectAsync(id, cancellationToken);
}
