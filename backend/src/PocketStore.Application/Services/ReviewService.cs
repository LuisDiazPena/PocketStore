using PocketStore.Application.Common;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Services;

/// <summary>Public review lists and verified-buyer reviews (§5 Reviews).</summary>
public sealed class ReviewService(IReviewRepository reviews, ICatalogQueries catalog, IUnitOfWork unitOfWork)
{
    /// <summary>Lists the approved reviews of a visible product, newest first.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="request">Paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of reviews.</returns>
    /// <exception cref="NotFoundException">The product is not visible.</exception>
    public async Task<PagedResult<ReviewDto>> ListApprovedAsync(Guid productId, PageRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await EnsureVisibleAsync(productId, cancellationToken);
        var (page, pageSize) = Paging.Normalize(request.Page, request.PageSize);
        return await reviews.ListApprovedAsync(productId, page, pageSize, cancellationToken);
    }

    /// <summary>Tells whether the caller may review a visible product.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The eligibility.</returns>
    /// <exception cref="NotFoundException">The product is not visible.</exception>
    public async Task<ReviewEligibilityDto> GetEligibilityAsync(Guid userId, Guid productId, CancellationToken cancellationToken)
    {
        await EnsureVisibleAsync(productId, cancellationToken);
        var existing = await reviews.FindStatusAsync(userId, productId, cancellationToken);
        var delivered = await reviews.FindDeliveredOrderItemIdAsync(userId, productId, cancellationToken) is not null;
        return new ReviewEligibilityDto(delivered && existing is null, delivered, existing);
    }

    /// <summary>Creates a pending review; only verified buyers may review, once per product.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="request">Review data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The pending review.</returns>
    /// <exception cref="NotFoundException">The product is not visible.</exception>
    /// <exception cref="ForbiddenException">The caller has no delivered purchase of the product.</exception>
    /// <exception cref="ConflictException">The caller already reviewed the product.</exception>
    public async Task<ReviewDto> CreateAsync(Guid userId, Guid productId, CreateReviewRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await EnsureVisibleAsync(productId, cancellationToken);
        if (await reviews.FindStatusAsync(userId, productId, cancellationToken) is not null)
        {
            throw AlreadyReviewed();
        }

        var orderItemId = await reviews.FindDeliveredOrderItemIdAsync(userId, productId, cancellationToken)
            ?? throw new ForbiddenException("Only customers with a delivered order of this product can review it.");
        var review = Review.Create(productId, userId, orderItemId, request.Rating, request.Title, request.Body);
        reviews.Add(review);
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateKeyException)
        {
            // A parallel request won the unique (UserId, ProductId) index.
            throw AlreadyReviewed();
        }

        return await reviews.GetDtoAsync(review.Id, cancellationToken) ?? throw new NotFoundException("Review");
    }

    private static ConflictException AlreadyReviewed() => new("You have already reviewed this product.");

    private async Task EnsureVisibleAsync(Guid productId, CancellationToken cancellationToken)
    {
        if ((await catalog.GetSummariesAsync([productId], cancellationToken)).Count == 0)
        {
            throw new NotFoundException("Product");
        }
    }
}
