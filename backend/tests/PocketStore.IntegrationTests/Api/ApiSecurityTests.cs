using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.DTOs;
using PocketStore.Infrastructure.Persistence;
using PocketStore.IntegrationTests.Application;

namespace PocketStore.IntegrationTests.Api;

/// <summary>HTTP-level security: policies, ownership, ProblemDetails, CSRF header, rate limits and headers.</summary>
public sealed class ApiSecurityTests(SqlServerFixture sql)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Policies_AnonymousGets401_WrongRoleGets403_PublicEndpointsAreOpen()
    {
        await using var factory = new ApiFactory(sql);
        using var anonymous = factory.NewClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/cart", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await anonymous.GetAsync("/api/categories", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await anonymous.GetAsync("/api/settings/public", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await anonymous.GetAsync("/health", Ct)).StatusCode);

        using var customer = await factory.SignedInClientAsync(TestApp.DemoCustomerEmail, TestServices.DemoPassword, Ct);
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.GetAsync("/api/admin/metrics", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.GetAsync("/api/vendor/dashboard", Ct)).StatusCode);

        using var admin = await factory.SignedInClientAsync(TestServices.AdminEmail, TestServices.AdminPassword, Ct);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/admin/metrics", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await admin.GetAsync("/api/cart", Ct)).StatusCode);
    }

    [Fact]
    public async Task VendorA_UpdatingVendorBProduct_Gets404()
    {
        await using var factory = new ApiFactory(sql);
        Guid foreignProduct;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PocketStoreDbContext>();
            foreignProduct = await db.Products
                .Where(p => db.Vendors.Any(v => v.Id == p.VendorId && v.StoreName == "Casa & Estilo"))
                .Select(p => p.Id)
                .FirstAsync(Ct);
        }

        using var vendorA = await factory.SignedInClientAsync("vendor.tecnomundo@example.com", TestServices.DemoPassword, Ct);
        var response = await vendorA.PutAsync(
            $"/api/vendor/products/{foreignProduct}",
            System.Net.Http.Json.JsonContent.Create(new UpdateProductRequest(Guid.NewGuid(), "Hijacked", "Hijacked", "Hijacked", false)),
            Ct);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Errors_AreProblemDetailsWithTraceId()
    {
        await using var factory = new ApiFactory(sql);
        using var client = factory.NewClient();

        var notFound = await client.GetAsync("/api/products/does-not-exist", Ct);
        Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        Assert.Equal("application/problem+json", notFound.Content.Headers.ContentType?.MediaType);
        using (var body = JsonDocument.Parse(await notFound.Content.ReadAsStringAsync(Ct)))
        {
            Assert.True(body.RootElement.TryGetProperty("traceId", out _));
            Assert.False(body.RootElement.TryGetProperty("exception", out _));
        }

        var invalid = await client.PostJsonAsync("/api/auth/register", new RegisterRequest("not-an-email", "short", "", ""), Ct);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        using (var body = JsonDocument.Parse(await invalid.Content.ReadAsStringAsync(Ct)))
        {
            var errors = body.RootElement.GetProperty("errors");
            Assert.True(errors.TryGetProperty("email", out _));
            Assert.True(errors.TryGetProperty("password", out _));
            Assert.True(body.RootElement.TryGetProperty("traceId", out _));
        }

        var unauthorized = await client.GetAsync("/api/orders/mine", Ct);
        Assert.Equal("application/problem+json", unauthorized.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Refresh_WithoutCsrfHeader_Returns400()
    {
        await using var factory = new ApiFactory(sql);
        using var client = await factory.SignedInClientAsync(TestApp.DemoCustomerEmail, TestServices.DemoPassword, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync("/api/auth/refresh", null, Ct)).StatusCode);
    }

    [Fact]
    public async Task AuthEndpoints_SixthRequestInAMinute_Returns429()
    {
        await using var factory = new ApiFactory(sql, authPerMinute: 5);
        using var client = factory.NewClient();
        var credentials = new LoginRequest("nobody@example.com", "Wrong-Pass-2026");
        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostJsonAsync("/api/auth/login", credentials, Ct)).StatusCode);
        }

        var limited = await client.PostJsonAsync("/api/auth/login", credentials, Ct);
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.True(limited.Headers.Contains("Retry-After"));
    }

    [Fact]
    public async Task Responses_CarrySecurityHeaders()
    {
        await using var factory = new ApiFactory(sql);
        using var client = factory.NewClient();
        foreach (var url in new[] { "/health", "/api/products/does-not-exist" })
        {
            var response = await client.GetAsync(url, Ct);
            Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
            Assert.Equal("DENY", Assert.Single(response.Headers.GetValues("X-Frame-Options")));
            Assert.Equal("strict-origin-when-cross-origin", Assert.Single(response.Headers.GetValues("Referrer-Policy")));
        }
    }
}
