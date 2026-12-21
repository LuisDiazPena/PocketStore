using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Review persistence, verified-buyer lookups and review read models.</summary>
public interface IReviewRepository
{
    /// <summary>
    /// Finds an order item of the product bought by the user in a <see cref="VendorOrderStatus.Delivered"/> vendor order.
    /// </summary>
    /// <param name="userId">Customer.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The earliest such order item id, or <see langword="null"/> when the user is not a verified buyer.</returns>
    Task<Guid?> FindDeliveredOrderItemIdAsync(Guid userId, Guid productId, CancellationToken cancellationToken);

    /// <summary>Gets the status of the user's review of a product.</summary>
    /// <param name="userId">Customer.</param>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The status, or <see langword="null"/> when there is no review.</returns>
    Task<ReviewStatus?> FindStatusAsync(Guid userId, Guid productId, CancellationToken cancellationToken);

    /// <summary>Gets a review for moderation.</summary>
    /// <param name="reviewId">Review id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked review, or <see langword="null"/>.</returns>
    Task<Review?> GetAsync(Guid reviewId, CancellationToken cancellationToken);

    /// <summary>Gets a product to update its rating summary.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked product without children, or <see langword="null"/>.</returns>
    Task<Product?> GetProductAsync(Guid productId, CancellationToken cancellationToken);

    /// <summary>Lists the ratings of every approved review of a product.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ratings.</returns>
    Task<IReadOnlyList<int>> ListApprovedRatingsAsync(Guid productId, CancellationToken cancellationToken);

    /// <summary>Lists approved reviews of a product, newest first.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="page">1-based page.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of reviews.</returns>
    Task<PagedResult<ReviewDto>> ListApprovedAsync(Guid productId, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets one review as the public DTO.</summary>
    /// <param name="reviewId">Review id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The review, or <see langword="null"/>.</returns>
    Task<ReviewDto?> GetDtoAsync(Guid reviewId, CancellationToken cancellationToken);

    /// <summary>Lists reviews for moderation, oldest first so the queue is worked in order.</summary>
    /// <param name="status">Status filter, or <see langword="null"/> for all.</param>
    /// <param name="page">1-based page.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of reviews.</returns>
    Task<PagedResult<AdminReviewDto>> ListForAdminAsync(ReviewStatus? status, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets one review as the admin DTO.</summary>
    /// <param name="reviewId">Review id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The review, or <see langword="null"/>.</returns>
    Task<AdminReviewDto?> GetAdminViewAsync(Guid reviewId, CancellationToken cancellationToken);

    /// <summary>Tracks a new review.</summary>
    /// <param name="review">The review.</param>
    void Add(Review review);
}
