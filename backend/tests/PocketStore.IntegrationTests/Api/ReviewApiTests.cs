using System.Net;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Enums;

namespace PocketStore.IntegrationTests.Api;

/// <summary>Phase 9: review endpoints over HTTP, as the SPA calls them.</summary>
public sealed class ReviewApiTests(SqlServerFixture sql)
{
    private const string CustomerEmail = "customer@example.com";
    private const string VendorEmail = "vendor.tecnomundo@example.com";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task VerifiedBuyerReviews_AdminApproves_PdpAndSearchShowTheRating()
    {
        await using var factory = new ApiFactory(sql);
        using var anonymous = factory.NewClient();
        using var customer = await factory.SignedInClientAsync(CustomerEmail, TestServices.DemoPassword, Ct);
        using var vendor = await factory.SignedInClientAsync(VendorEmail, TestServices.DemoPassword, Ct);
        using var admin = await factory.SignedInClientAsync(TestServices.AdminEmail, TestServices.AdminPassword, Ct);

        var vendorProducts = await (await vendor.GetAsync("/api/vendor/products?pageSize=50", Ct)).ReadAsync<PagedResult<VendorProductSummaryDto>>(Ct);
        var slug = vendorProducts.Items.First(p => p.IsActive).Slug;
        var product = await (await anonymous.GetAsync($"/api/products/{slug}", Ct)).ReadAsync<ProductDetailDto>(Ct);
        var reviewsUrl = $"/api/products/{product.Id}/reviews";
        var request = new CreateReviewRequest(5, "Excellent", "Exactly as described.");

        Assert.Empty((await (await anonymous.GetAsync(reviewsUrl, Ct)).ReadAsync<PagedResult<ReviewDto>>(Ct)).Items);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostJsonAsync(reviewsUrl, request, Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await vendor.PostJsonAsync(reviewsUrl, request, Ct)).StatusCode);
        Assert.False((await (await customer.GetAsync($"{reviewsUrl}/eligibility", Ct)).ReadAsync<ReviewEligibilityDto>(Ct)).CanReview);
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.PostJsonAsync(reviewsUrl, request, Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"/api/products/{Guid.NewGuid()}/reviews", Ct)).StatusCode);

        await BuyAndDeliverAsync(customer, vendor, product.Variants.First(v => v.Stock > 0).Id);

        Assert.True((await (await customer.GetAsync($"{reviewsUrl}/eligibility", Ct)).ReadAsync<ReviewEligibilityDto>(Ct)).CanReview);
        Assert.Equal(HttpStatusCode.BadRequest, (await customer.PostJsonAsync(reviewsUrl, request with { Rating = 0 }, Ct)).StatusCode);
        var created = await (await customer.PostJsonAsync(reviewsUrl, request, Ct)).ReadAsync<ReviewDto>(Ct, HttpStatusCode.Created);
        Assert.Equal(ReviewStatus.Pending, created.Status);
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PostJsonAsync(reviewsUrl, request, Ct)).StatusCode);

        Assert.Equal(HttpStatusCode.Forbidden, (await customer.GetAsync("/api/admin/reviews", Ct)).StatusCode);
        var queue = await (await admin.GetAsync("/api/admin/reviews?status=Pending", Ct)).ReadAsync<PagedResult<AdminReviewDto>>(Ct);
        var queued = Assert.Single(queue.Items);
        Assert.Equal(CustomerEmail, queued.AuthorEmail);
        Assert.Equal(slug, queued.ProductSlug);
        var approved = await (await admin.PostAsync($"/api/admin/reviews/{created.Id}/approve", null, Ct)).ReadAsync<AdminReviewDto>(Ct);
        Assert.Equal(ReviewStatus.Approved, approved.Status);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsync($"/api/admin/reviews/{created.Id}/reject", null, Ct)).StatusCode);

        var publicReviews = await (await anonymous.GetAsync(reviewsUrl, Ct)).ReadAsync<PagedResult<ReviewDto>>(Ct);
        var shown = Assert.Single(publicReviews.Items);
        Assert.DoesNotContain("@", shown.AuthorName, StringComparison.Ordinal);
        var pdp = await (await anonymous.GetAsync($"/api/products/{slug}", Ct)).ReadAsync<ProductDetailDto>(Ct);
        Assert.Equal((5m, 1), (pdp.AverageRating, pdp.ReviewCount));

        var filtered = await (await anonymous.GetAsync("/api/products?minRating=4&sort=rating", Ct)).ReadAsync<ProductSearchResult>(Ct);
        Assert.Equal(product.Id, Assert.Single(filtered.Items).Id);
        Assert.Equal(HttpStatusCode.BadRequest, (await anonymous.GetAsync("/api/products?minRating=5", Ct)).StatusCode);
    }

    private static async Task BuyAndDeliverAsync(HttpClient customer, HttpClient vendor, Guid variantId)
    {
        var addresses = await (await customer.GetAsync("/api/account/addresses", Ct)).ReadAsync<List<AddressDto>>(Ct);
        await (await customer.PostJsonAsync("/api/cart/items", new AddCartItemRequest(variantId, 1), Ct)).ReadAsync<CartDto>(Ct);
        using var message = new HttpRequestMessage(HttpMethod.Post, "/api/checkout/orders")
        {
            Content = System.Net.Http.Json.JsonContent.Create(
                new PlaceOrderRequest(addresses.Single(a => a.IsDefault).Id, null, DisplayCurrency.DOP, PaymentMethod.CashOnDelivery, null),
                options: ApiFactory.Json),
        };
        message.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("N"));
        var order = await (await customer.SendAsync(message, Ct)).ReadAsync<OrderDetailDto>(Ct);
        var vendorOrderId = Assert.Single(order.VendorOrders).Id;
        foreach (var status in new[] { VendorOrderStatus.Preparing, VendorOrderStatus.Shipped, VendorOrderStatus.Delivered })
        {
            await (await vendor.PostJsonAsync($"/api/vendor/orders/{vendorOrderId}/status",
                new ChangeVendorOrderStatusRequest(status, null), Ct)).ReadAsync<VendorPanelOrderDto>(Ct);
        }
    }
}
