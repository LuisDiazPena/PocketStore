using PocketStore.Application.Common;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Services;

/// <summary>Admin review moderation; approvals recompute the product rating in the same transaction.</summary>
public sealed class ReviewModerationService(IReviewRepository reviews, IUnitOfWork unitOfWork)
{
    /// <summary>Lists reviews for moderation.</summary>
    /// <param name="request">Status filter and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of reviews.</returns>
    public Task<PagedResult<AdminReviewDto>> ListAsync(ReviewListRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var (page, pageSize) = Paging.Normalize(request.Page, request.PageSize);
        return reviews.ListForAdminAsync(request.Status, page, pageSize, cancellationToken);
    }

    /// <summary>Approves a pending review and recomputes the product's average rating and review count.</summary>
    /// <param name="reviewId">Review id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The review.</returns>
    /// <exception cref="NotFoundException">Unknown review.</exception>
    /// <exception cref="Domain.Exceptions.InvalidStatusTransitionException">The review is not pending.</exception>
    public async Task<AdminReviewDto> ApproveAsync(Guid reviewId, CancellationToken cancellationToken)
    {
        await unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var review = await GetReviewAsync(reviewId, ct);
                review.Approve();
                await unitOfWork.SaveChangesAsync(ct);

                // Read after the status write inside the transaction, so concurrent approvals of the same
                // product serialize on the review rows instead of overwriting each other's summary.
                var product = await reviews.GetProductAsync(review.ProductId, ct) ?? throw new NotFoundException("Product");
                product.ApplyApprovedRatings(await reviews.ListApprovedRatingsAsync(review.ProductId, ct));
                await unitOfWork.SaveChangesAsync(ct);
                return true;
            },
            cancellationToken);
        return await AdminViewAsync(reviewId, cancellationToken);
    }

    /// <summary>Rejects a pending review; rejected reviews never count in the rating.</summary>
    /// <param name="reviewId">Review id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The review.</returns>
    /// <exception cref="NotFoundException">Unknown review.</exception>
    /// <exception cref="Domain.Exceptions.InvalidStatusTransitionException">The review is not pending.</exception>
    public async Task<AdminReviewDto> RejectAsync(Guid reviewId, CancellationToken cancellationToken)
    {
        var review = await GetReviewAsync(reviewId, cancellationToken);
        review.Reject();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await AdminViewAsync(reviewId, cancellationToken);
    }

    private async Task<Review> GetReviewAsync(Guid reviewId, CancellationToken cancellationToken) =>
        await reviews.GetAsync(reviewId, cancellationToken) ?? throw new NotFoundException("Review");

    private async Task<AdminReviewDto> AdminViewAsync(Guid reviewId, CancellationToken cancellationToken) =>
        await reviews.GetAdminViewAsync(reviewId, cancellationToken) ?? throw new NotFoundException("Review");
}
