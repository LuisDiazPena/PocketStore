using PocketStore.Domain.Common;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;

namespace PocketStore.Domain.Entities;

/// <summary>A verified-buyer product review (used from Phase 9; one per user and product).</summary>
public sealed class Review : Entity
{
    /// <summary>Maximum title length.</summary>
    public const int TitleMaxLength = 120;

    /// <summary>Maximum body length.</summary>
    public const int BodyMaxLength = 2000;

    /// <summary>Lowest rating.</summary>
    public const int MinRating = 1;

    /// <summary>Highest rating.</summary>
    public const int MaxRating = 5;

    private Review()
    {
        Title = Body = string.Empty;
    }

    /// <summary>Gets the product id.</summary>
    public Guid ProductId { get; private set; }

    /// <summary>Gets the author user id.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Gets the delivered order item that proves the purchase.</summary>
    public Guid OrderItemId { get; private set; }

    /// <summary>Gets the rating from 1 to 5.</summary>
    public int Rating { get; private set; }

    /// <summary>Gets the title.</summary>
    public string Title { get; private set; }

    /// <summary>Gets the body.</summary>
    public string Body { get; private set; }

    /// <summary>Gets the moderation status.</summary>
    public ReviewStatus Status { get; private set; }

    /// <summary>Creates a pending review.</summary>
    /// <param name="productId">Product id.</param>
    /// <param name="userId">Author user id.</param>
    /// <param name="orderItemId">Delivered order item id.</param>
    /// <param name="rating">Rating from 1 to 5.</param>
    /// <param name="title">Title.</param>
    /// <param name="body">Body.</param>
    /// <returns>The review.</returns>
    /// <exception cref="DomainValidationException">A value is out of range.</exception>
    public static Review Create(Guid productId, Guid userId, Guid orderItemId, int rating, string title, string body) => new()
    {
        ProductId = Guard.NotEmpty(productId, nameof(ProductId)),
        UserId = Guard.NotEmpty(userId, nameof(UserId)),
        OrderItemId = Guard.NotEmpty(orderItemId, nameof(OrderItemId)),
        Rating = rating is >= MinRating and <= MaxRating ? rating : throw new DomainValidationException("Rating must be between 1 and 5."),
        Title = Guard.Required(title, nameof(Title), TitleMaxLength),
        Body = Guard.Required(body, nameof(Body), BodyMaxLength),
        Status = ReviewStatus.Pending,
    };

    /// <summary>Approves a pending review.</summary>
    /// <exception cref="InvalidStatusTransitionException">The review is not pending.</exception>
    public void Approve() => Moderate(ReviewStatus.Approved);

    /// <summary>Rejects a pending review.</summary>
    /// <exception cref="InvalidStatusTransitionException">The review is not pending.</exception>
    public void Reject() => Moderate(ReviewStatus.Rejected);

    private void Moderate(ReviewStatus target)
    {
        if (Status != ReviewStatus.Pending)
        {
            throw new InvalidStatusTransitionException(nameof(Review), Status.ToString(), target.ToString());
        }

        Status = target;
    }
}
