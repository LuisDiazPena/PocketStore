using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IReviewRepository"/>.</summary>
internal sealed class ReviewRepository(PocketStoreDbContext db) : IReviewRepository
{
    /// <inheritdoc />
    public Task<Guid?> FindDeliveredOrderItemIdAsync(Guid userId, Guid productId, CancellationToken cancellationToken) =>
        (from item in db.OrderItems
         join variant in db.ProductVariants on item.VariantId equals variant.Id
         join vendorOrder in db.VendorOrders on item.VendorOrderId equals vendorOrder.Id
         join order in db.Orders on vendorOrder.OrderId equals order.Id
         where variant.ProductId == productId
               && order.CustomerId == userId
               && vendorOrder.Status == VendorOrderStatus.Delivered
         orderby item.CreatedAt, item.Id
         select (Guid?)item.Id)
        .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<ReviewStatus?> FindStatusAsync(Guid userId, Guid productId, CancellationToken cancellationToken) =>
        db.Reviews
            .Where(r => r.UserId == userId && r.ProductId == productId)
            .Select(r => (ReviewStatus?)r.Status)
            .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Review?> GetAsync(Guid reviewId, CancellationToken cancellationToken) =>
        db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId, cancellationToken);

    /// <inheritdoc />
    public Task<Product?> GetProductAsync(Guid productId, CancellationToken cancellationToken) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<int>> ListApprovedRatingsAsync(Guid productId, CancellationToken cancellationToken) =>
        await db.Reviews
            .Where(r => r.ProductId == productId && r.Status == ReviewStatus.Approved)
            .Select(r => r.Rating)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<PagedResult<ReviewDto>> ListApprovedAsync(Guid productId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.Reviews.Where(r => r.ProductId == productId && r.Status == ReviewStatus.Approved);
        var total = await query.CountAsync(cancellationToken);
        var rows = await Rows(query
                .OrderByDescending(r => r.CreatedAt)
                .ThenBy(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize))
            .ToListAsync(cancellationToken);
        // The join after paging does not keep the SQL order, so the page is re-sorted in memory.
        return new PagedResult<ReviewDto>(rows.OrderByDescending(r => r.CreatedAt).Select(ToDto).ToList(), page, pageSize, total);
    }

    /// <inheritdoc />
    public async Task<ReviewDto?> GetDtoAsync(Guid reviewId, CancellationToken cancellationToken)
    {
        var row = await Rows(db.Reviews.Where(r => r.Id == reviewId)).FirstOrDefaultAsync(cancellationToken);
        return row is null ? null : ToDto(row);
    }

    /// <inheritdoc />
    public async Task<PagedResult<AdminReviewDto>> ListForAdminAsync(ReviewStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = status is null ? db.Reviews : db.Reviews.Where(r => r.Status == status);
        var total = await query.CountAsync(cancellationToken);
        var rows = await Rows(query
                .OrderBy(r => r.CreatedAt)
                .ThenBy(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize))
            .ToListAsync(cancellationToken);
        return new PagedResult<AdminReviewDto>(rows.OrderBy(r => r.CreatedAt).Select(ToAdminDto).ToList(), page, pageSize, total);
    }

    /// <inheritdoc />
    public async Task<AdminReviewDto?> GetAdminViewAsync(Guid reviewId, CancellationToken cancellationToken)
    {
        var row = await Rows(db.Reviews.Where(r => r.Id == reviewId)).FirstOrDefaultAsync(cancellationToken);
        return row is null ? null : ToAdminDto(row);
    }

    /// <inheritdoc />
    public void Add(Review review) => db.Reviews.Add(review);

    // Public lists show the first name and last-name initial only, never the email (privacy).
    private static string DisplayName(string firstName, string lastName) =>
        lastName.Length == 0 ? firstName : $"{firstName} {char.ToUpperInvariant(lastName[0])}.";

    private static ReviewDto ToDto(ReviewRow r) =>
        new(r.Id, r.ProductId, r.Rating, r.Title, r.Body, DisplayName(r.FirstName, r.LastName), r.Status, r.CreatedAt);

    private static AdminReviewDto ToAdminDto(ReviewRow r) =>
        new(r.Id, r.ProductId, r.ProductName, r.ProductSlug, DisplayName(r.FirstName, r.LastName), r.Email, r.Rating, r.Title, r.Body, r.Status, r.CreatedAt);

    private IQueryable<ReviewRow> Rows(IQueryable<Review> reviews) =>
        from r in reviews.AsNoTracking()
        join u in db.Users on r.UserId equals u.Id
        join p in db.Products on r.ProductId equals p.Id
        select new ReviewRow(
            r.Id,
            r.ProductId,
            p.Name,
            p.Slug,
            u.FirstName,
            u.LastName,
            u.Email ?? string.Empty,
            r.Rating,
            r.Title,
            r.Body,
            r.Status,
            r.CreatedAt);

    private sealed record ReviewRow(
        Guid Id,
        Guid ProductId,
        string ProductName,
        string ProductSlug,
        string FirstName,
        string LastName,
        string Email,
        int Rating,
        string Title,
        string Body,
        ReviewStatus Status,
        DateTime CreatedAt);
}
