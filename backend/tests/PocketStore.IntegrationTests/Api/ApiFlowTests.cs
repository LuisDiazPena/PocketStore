using System.Net;
using System.Net.Http.Headers;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Enums;
using PocketStore.WebApi.Contracts;

namespace PocketStore.IntegrationTests.Api;

/// <summary>The PocketStore.http flow over the real HTTP pipeline.</summary>
public sealed class ApiFlowTests(SqlServerFixture sql)
{
    private const string VendorEmail = "vendor.tecnomundo@example.com";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Search_RepeatedBrandAndVendorKeys_AreBoundAndFilter()
    {
        await using var factory = new ApiFactory(sql);
        using var client = factory.NewClient();
        var all = await (await client.GetAsync("/api/products?pageSize=50", Ct)).ReadAsync<ProductSearchResult>(Ct);
        var brands = all.Facets.Brands.Take(2).Select(b => b.Value).ToArray();
        var vendor = all.Facets.Vendors[0].Value;

        var byBrand = await (await client.GetAsync(
            $"/api/products?pageSize=50&brands={Uri.EscapeDataString(brands[0])}&brands={Uri.EscapeDataString(brands[1])}", Ct))
            .ReadAsync<ProductSearchResult>(Ct);
        Assert.NotEmpty(byBrand.Items);
        Assert.True(byBrand.Total < all.Total);
        Assert.All(byBrand.Items, p => Assert.Contains(p.Brand, brands));

        var byVendor = await (await client.GetAsync($"/api/products?pageSize=50&vendorIds={vendor}", Ct)).ReadAsync<ProductSearchResult>(Ct);
        Assert.NotEmpty(byVendor.Items);
        Assert.True(byVendor.Total < all.Total);
        Assert.All(byVendor.Items, p => Assert.Equal(vendor, p.VendorId.ToString()));
    }

    [Fact]
    public async Task FullFlow_RegisterLoginRefreshCartQuoteOrder_VendorShipsAndDelivers()
    {
        await using var factory = new ApiFactory(sql);
        using var customer = factory.NewClient();
        const string email = "flow@example.com";

        var registered = await (await customer.PostJsonAsync("/api/auth/register",
            new RegisterRequest(email, TestServices.DemoPassword, "Flow", "Tester"), Ct)).ReadAsync<AuthResponse>(Ct);
        Assert.Contains("Customer", registered.User.Roles);

        var login = await customer.PostJsonAsync("/api/auth/login", new LoginRequest(email, TestServices.DemoPassword), Ct);
        await login.ReadAsync<AuthResponse>(Ct);
        var cookie = Assert.Single(login.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("ps_rt=", cookie, StringComparison.Ordinal);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/auth", cookie, StringComparison.OrdinalIgnoreCase);

        using var refreshRequest = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh");
        refreshRequest.Headers.Add("X-Requested-With", "PocketStore");
        var refreshed = await (await customer.SendAsync(refreshRequest, Ct)).ReadAsync<AuthResponse>(Ct);
        customer.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", refreshed.AccessToken);

        var me = await (await customer.GetAsync("/api/auth/me", Ct)).ReadAsync<CurrentUserDto>(Ct);
        Assert.Equal(email, me.Email);

        var address = await (await customer.PostJsonAsync("/api/account/addresses",
            new AddressRequest("Flow Tester", "809-555-0100", "Calle 1", null, "Santo Domingo", "Distrito Nacional", "10101", "DO", true), Ct))
            .ReadAsync<AddressDto>(Ct, HttpStatusCode.Created);

        var search = await (await customer.GetAsync("/api/products?q=SoundMax&inStock=true&sort=price_asc&brands=SoundMax", Ct))
            .ReadAsync<ProductSearchResult>(Ct);
        var summary = Assert.Single(search.Items);
        var product = await (await customer.GetAsync($"/api/products/{summary.Slug}", Ct)).ReadAsync<ProductDetailDto>(Ct);

        var cart = await (await customer.PostJsonAsync("/api/cart/items", new AddCartItemRequest(product.Variants[0].Id, 1), Ct))
            .ReadAsync<CartDto>(Ct);
        Assert.Equal(1, cart.ItemCount);

        var quote = await (await customer.PostJsonAsync("/api/checkout/quote",
            new QuoteRequest(address.Id, "BIENVENIDO10", DisplayCurrency.DOP), Ct)).ReadAsync<QuoteDto>(Ct);

        var placement = new PlaceOrderRequest(address.Id, "BIENVENIDO10", DisplayCurrency.DOP, PaymentMethod.MockCard,
            new CardDetails("4242424242424242", 12, DateTime.UtcNow.Year + 2, "123", "Flow Tester"));
        var order = await PlaceOrderAsync(customer, "flow-order-0001", placement);
        Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
        Assert.Equal(quote.Amounts.Total, order.Amounts.Total);
        var again = await PlaceOrderAsync(customer, "flow-order-0001", placement);
        Assert.Equal(order.Id, again.Id);

        var mine = await (await customer.GetAsync("/api/orders/mine", Ct)).ReadAsync<PagedResult<OrderSummaryDto>>(Ct);
        Assert.Equal(1, mine.Total);

        using var vendor = await factory.SignedInClientAsync(VendorEmail, TestServices.DemoPassword, Ct);
        var vendorOrderId = Assert.Single(order.VendorOrders).Id;
        foreach (var status in new[] { VendorOrderStatus.Preparing, VendorOrderStatus.Shipped, VendorOrderStatus.Delivered })
        {
            var changed = await (await vendor.PostJsonAsync($"/api/vendor/orders/{vendorOrderId}/status",
                new ChangeVendorOrderStatusRequest(status, null), Ct)).ReadAsync<VendorPanelOrderDto>(Ct);
            Assert.Equal(status, changed.Status);
        }

        var final = await (await customer.GetAsync($"/api/orders/{order.Id}", Ct)).ReadAsync<OrderDetailDto>(Ct);
        Assert.Equal(OrderStatus.Completed, final.Status);

        Assert.Equal(HttpStatusCode.NoContent, (await customer.PostAsync("/api/auth/logout", null, Ct)).StatusCode);
        using var afterLogout = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh");
        afterLogout.Headers.Add("X-Requested-With", "PocketStore");
        Assert.Equal(HttpStatusCode.Unauthorized, (await customer.SendAsync(afterLogout, Ct)).StatusCode);
    }

    private static async Task<OrderDetailDto> PlaceOrderAsync(HttpClient client, string key, PlaceOrderRequest request)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, "/api/checkout/orders")
        {
            Content = System.Net.Http.Json.JsonContent.Create(request, options: ApiFactory.Json),
        };
        message.Headers.Add("Idempotency-Key", key);
        return await (await client.SendAsync(message, Ct)).ReadAsync<OrderDetailDto>(Ct);
    }
}
