using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;

namespace PocketStore.IntegrationTests.Application;

/// <summary>Phase 9: verified-buyer and duplicate-review rules, moderation and rating recompute (§5 Reviews).</summary>
public sealed class ReviewTests(SqlServerFixture sql)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task OnlyBuyersWithADeliveredVendorOrder_CanReview_AndOnlyOnce()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var buyer = await app.RegisterCustomerAsync("rita@example.com", Ct);
        var stranger = await app.RegisterCustomerAsync("sam@example.com", Ct);
        var variant = (await app.PurchasableVariantsAsync()).First();
        await app.AddToCartAsync(buyer.UserId, variant.VariantId, 1, Ct);
        var order = await app.PlaceOrderAsync(buyer.UserId, buyer.AddressId, TestApp.NewKey(), Ct);
        var vendorOrderId = Assert.Single(order.VendorOrders).Id;

        // Paid but not delivered yet: not a verified buyer.
        await Assert.ThrowsAsync<ForbiddenException>(() => CreateAsync(app, buyer.UserId, variant.ProductId, 5));
        Assert.False((await EligibilityAsync(app, buyer.UserId, variant.ProductId)).HasDeliveredPurchase);

        await DeliverAsync(app, variant.VendorId, vendorOrderId);

        var eligibility = await EligibilityAsync(app, buyer.UserId, variant.ProductId);
        Assert.True(eligibility.CanReview);
        Assert.Null(eligibility.ExistingReviewStatus);
        await Assert.ThrowsAsync<ForbiddenException>(() => CreateAsync(app, stranger.UserId, variant.ProductId, 5));

        var review = await CreateAsync(app, buyer.UserId, variant.ProductId, 4);
        Assert.Equal(ReviewStatus.Pending, review.Status);
        Assert.Equal("Test C.", review.AuthorName);

        await Assert.ThrowsAsync<ConflictException>(() => CreateAsync(app, buyer.UserId, variant.ProductId, 3));
        var after = await EligibilityAsync(app, buyer.UserId, variant.ProductId);
        Assert.False(after.CanReview);
        Assert.Equal(ReviewStatus.Pending, after.ExistingReviewStatus);
        Assert.Equal(1, await app.DbAsync(db => db.Reviews.CountAsync(r => r.ProductId == variant.ProductId, Ct)));

        // Pending reviews are not public and do not change the rating.
        var page = await app.RunAsync(sp => sp.GetRequiredService<ReviewService>().ListApprovedAsync(variant.ProductId, new PageRequest(), Ct));
        Assert.Empty(page.Items);
        Assert.Equal((0m, 0), await RatingAsync(app, variant.ProductId));
    }

    [Fact]
    public async Task ParallelDuplicateReviews_ExactlyOneIsStored()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var buyer = await app.RegisterCustomerAsync("tina@example.com", Ct);
        var variant = (await app.PurchasableVariantsAsync()).First();
        await app.AddToCartAsync(buyer.UserId, variant.VariantId, 1, Ct);
        var order = await app.PlaceOrderAsync(buyer.UserId, buyer.AddressId, TestApp.NewKey(), Ct);
        await DeliverAsync(app, variant.VendorId, Assert.Single(order.VendorOrders).Id);

        var attempts = await Task.WhenAll(Enumerable.Range(0, 4).Select(async i =>
        {
            try
            {
                await CreateAsync(app, buyer.UserId, variant.ProductId, 5);
                return true;
            }
            catch (ConflictException)
            {
                return false;
            }
        }));

        Assert.Equal(1, attempts.Count(ok => ok));
        Assert.Equal(1, await app.DbAsync(db => db.Reviews.CountAsync(r => r.ProductId == variant.ProductId, Ct)));
    }

    [Fact]
    public async Task Moderation_ApprovedReviewsRecomputeRating_RejectedOnesDoNotCount()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var variant = (await app.PurchasableVariantsAsync()).First();
        var reviewIds = new List<Guid>();
        foreach (var (email, rating) in new[] { ("una@example.com", 5), ("vic@example.com", 4), ("wes@example.com", 1) })
        {
            var buyer = await app.RegisterCustomerAsync(email, Ct);
            await app.AddToCartAsync(buyer.UserId, variant.VariantId, 1, Ct);
            var order = await app.PlaceOrderAsync(buyer.UserId, buyer.AddressId, TestApp.NewKey(), Ct);
            await DeliverAsync(app, variant.VendorId, Assert.Single(order.VendorOrders).Id);
            reviewIds.Add((await CreateAsync(app, buyer.UserId, variant.ProductId, rating)).Id);
        }

        var queue = await Moderate(app, m => m.ListAsync(new ReviewListRequest(ReviewStatus.Pending), Ct));
        Assert.Equal(3, queue.Total);

        await Moderate(app, m => m.ApproveAsync(reviewIds[0], Ct));
        Assert.Equal((5m, 1), await RatingAsync(app, variant.ProductId));
        await Moderate(app, m => m.ApproveAsync(reviewIds[1], Ct));
        var rejected = await Moderate(app, m => m.RejectAsync(reviewIds[2], Ct));
        Assert.Equal(ReviewStatus.Rejected, rejected.Status);
        Assert.Equal((4.5m, 2), await RatingAsync(app, variant.ProductId));

        await Assert.ThrowsAsync<InvalidStatusTransitionException>(() => Moderate(app, m => m.ApproveAsync(reviewIds[2], Ct)));
        await Assert.ThrowsAsync<InvalidStatusTransitionException>(() => Moderate(app, m => m.ApproveAsync(reviewIds[0], Ct)));
        await Assert.ThrowsAsync<NotFoundException>(() => Moderate(app, m => m.ApproveAsync(Guid.NewGuid(), Ct)));

        var visible = await app.RunAsync(sp => sp.GetRequiredService<ReviewService>().ListApprovedAsync(variant.ProductId, new PageRequest(), Ct));
        Assert.Equal([reviewIds[1], reviewIds[0]], visible.Items.Select(r => r.Id).ToArray());

        var catalog = await app.RunAsync(sp => sp.GetRequiredService<CatalogService>()
            .SearchAsync(new ProductSearchRequest { MinRating = 4, Sort = ProductSort.Rating, PageSize = 50 }, Ct));
        var card = Assert.Single(catalog.Items);
        Assert.Equal(variant.ProductId, card.Id);
        Assert.Equal(4.5m, card.AverageRating);
        var sorted = await app.RunAsync(sp => sp.GetRequiredService<CatalogService>()
            .SearchAsync(new ProductSearchRequest { Sort = ProductSort.Rating, PageSize = 50 }, Ct));
        Assert.Equal(variant.ProductId, sorted.Items[0].Id);
    }

    private static Task<ReviewDto> CreateAsync(TestApp app, Guid userId, Guid productId, int rating) =>
        app.RunAsync(sp => sp.GetRequiredService<ReviewService>()
            .CreateAsync(userId, productId, new CreateReviewRequest(rating, "Solid purchase", "Arrived on time and works."), Ct));

    private static Task<ReviewEligibilityDto> EligibilityAsync(TestApp app, Guid userId, Guid productId) =>
        app.RunAsync(sp => sp.GetRequiredService<ReviewService>().GetEligibilityAsync(userId, productId, Ct));

    private static Task<T> Moderate<T>(TestApp app, Func<ReviewModerationService, Task<T>> action) =>
        app.RunAsync(sp => action(sp.GetRequiredService<ReviewModerationService>()));

    private static Task<(decimal Average, int Count)> RatingAsync(TestApp app, Guid productId) =>
        app.DbAsync(async db => await db.Products
            .Where(p => p.Id == productId)
            .Select(p => new ValueTuple<decimal, int>(p.AverageRating, p.ReviewCount))
            .SingleAsync(Ct));

    private static async Task DeliverAsync(TestApp app, Guid vendorId, Guid vendorOrderId)
    {
        var vendorUserId = await app.DbAsync(db => db.Vendors.Where(v => v.Id == vendorId).Select(v => v.UserId).SingleAsync(Ct));
        foreach (var status in new[] { VendorOrderStatus.Preparing, VendorOrderStatus.Shipped, VendorOrderStatus.Delivered })
        {
            await app.RunAsync(sp => sp.GetRequiredService<VendorOrderService>()
                .ChangeStatusAsync(vendorId, vendorUserId, vendorOrderId, new ChangeVendorOrderStatusRequest(status, null), Ct));
        }
    }
}
