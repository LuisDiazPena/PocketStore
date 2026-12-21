using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Tests.Entities;

public class ReviewTests
{
    [Fact]
    public void New_review_is_pending_and_trimmed()
    {
        var review = Review.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 4, "  Great  ", " Works well ");

        Assert.Equal(ReviewStatus.Pending, review.Status);
        Assert.Equal("Great", review.Title);
        Assert.Equal("Works well", review.Body);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Rating_outside_one_to_five_is_rejected(int rating)
    {
        Assert.Throws<DomainValidationException>(() => Review.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), rating, "Title", "Body"));
    }

    [Fact]
    public void Pending_review_can_be_approved_once()
    {
        var review = Review.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 5, "Title", "Body");

        review.Approve();

        Assert.Equal(ReviewStatus.Approved, review.Status);
        Assert.Throws<InvalidStatusTransitionException>(review.Reject);
        Assert.Throws<InvalidStatusTransitionException>(review.Approve);
    }

    [Fact]
    public void Rejected_review_cannot_be_approved()
    {
        var review = Review.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 2, "Title", "Body");

        review.Reject();

        Assert.Equal(ReviewStatus.Rejected, review.Status);
        Assert.Throws<InvalidStatusTransitionException>(review.Approve);
    }

    [Theory]
    [InlineData(new int[0], 0, 0)]
    [InlineData(new[] { 5 }, 5, 1)]
    [InlineData(new[] { 5, 4, 4 }, 4.33, 3)]
    [InlineData(new[] { 5, 5, 4, 4, 4, 4, 4, 3 }, 4.12, 8)] // 4.125 rounds half to even
    [InlineData(new[] { 5, 4, 4, 4, 4, 4, 4, 4 }, 4.12, 8)] // 4.125 again, from another mix
    [InlineData(new[] { 5, 5, 5, 4, 4, 4, 4, 4 }, 4.38, 8)] // 4.375 rounds half to even (up)
    public void Approved_ratings_recompute_the_summary(int[] ratings, double expectedAverage, int expectedCount)
    {
        var product = CreateProduct();

        product.ApplyApprovedRatings(ratings);

        Assert.Equal((decimal)expectedAverage, product.AverageRating);
        Assert.Equal(expectedCount, product.ReviewCount);
    }

    [Fact]
    public void Out_of_range_rating_in_summary_is_rejected()
    {
        var product = CreateProduct();

        Assert.Throws<DomainValidationException>(() => product.ApplyApprovedRatings([5, 6]));
        Assert.Equal(0, product.ReviewCount);
    }

    private static Product CreateProduct() =>
        Product.Create(Guid.NewGuid(), Guid.NewGuid(), "Lamp", "Desk lamp", "Lumo", new VariantSpec("LAMP-1", null, null, null, 100m, 1));
}
