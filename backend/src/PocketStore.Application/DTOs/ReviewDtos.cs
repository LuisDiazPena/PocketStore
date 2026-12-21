using PocketStore.Domain.Enums;

namespace PocketStore.Application.DTOs;

/// <summary>A verified buyer's review of a product.</summary>
/// <param name="Rating">Rating from 1 to 5.</param>
/// <param name="Title">Title.</param>
/// <param name="Body">Body.</param>
public sealed record CreateReviewRequest(int Rating, string Title, string Body);

/// <summary>A review as shoppers see it (public lists show approved reviews only).</summary>
/// <param name="Id">Review id.</param>
/// <param name="ProductId">Product id.</param>
/// <param name="Rating">Rating from 1 to 5.</param>
/// <param name="Title">Title.</param>
/// <param name="Body">Body.</param>
/// <param name="AuthorName">First name plus last-name initial; never the email.</param>
/// <param name="Status">Moderation status.</param>
/// <param name="CreatedAt">Creation time (UTC).</param>
public sealed record ReviewDto(
    Guid Id,
    Guid ProductId,
    int Rating,
    string Title,
    string Body,
    string AuthorName,
    ReviewStatus Status,
    DateTime CreatedAt);

/// <summary>Whether the caller may review a product.</summary>
/// <param name="CanReview">The caller has a delivered purchase and no review yet.</param>
/// <param name="HasDeliveredPurchase">The caller has an item of the product in a delivered vendor order.</param>
/// <param name="ExistingReviewStatus">Status of the caller's review, if one exists.</param>
public sealed record ReviewEligibilityDto(bool CanReview, bool HasDeliveredPurchase, ReviewStatus? ExistingReviewStatus);

/// <summary>Filter and paging for the admin moderation queue.</summary>
/// <param name="Status">Status filter; all statuses when null.</param>
/// <param name="Page">1-based page.</param>
/// <param name="PageSize">Page size.</param>
public sealed record ReviewListRequest(ReviewStatus? Status, int Page = 1, int PageSize = Common.Paging.DefaultPageSize);

/// <summary>A review in the admin moderation queue.</summary>
/// <param name="Id">Review id.</param>
/// <param name="ProductId">Product id.</param>
/// <param name="ProductName">Product name.</param>
/// <param name="ProductSlug">Product slug.</param>
/// <param name="AuthorName">Author display name.</param>
/// <param name="AuthorEmail">Author email (admins only).</param>
/// <param name="Rating">Rating from 1 to 5.</param>
/// <param name="Title">Title.</param>
/// <param name="Body">Body.</param>
/// <param name="Status">Moderation status.</param>
/// <param name="CreatedAt">Creation time (UTC).</param>
public sealed record AdminReviewDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string ProductSlug,
    string AuthorName,
    string AuthorEmail,
    int Rating,
    string Title,
    string Body,
    ReviewStatus Status,
    DateTime CreatedAt);
