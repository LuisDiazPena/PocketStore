using System.Net;
using System.Net.Http.Json;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Enums;
using PocketStore.WebApi.Contracts;

namespace PocketStore.IntegrationTests.Api;

/// <summary>Phase 7: the vendor and admin panel CRUDs over HTTP, exactly as the SPA calls them.</summary>
public sealed class PanelCrudTests(SqlServerFixture sql)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task VendorApplication_AdminApprovesSuspendsAndReapproves_VendorGainsCatalogAccess()
    {
        await using var factory = new ApiFactory(sql);
        using var applicant = factory.NewClient();
        const string email = "panel.vendor@example.com";
        var applied = await (await applicant.PostJsonAsync("/api/auth/register-vendor",
            new RegisterVendorRequest(email, TestServices.DemoPassword, "Panel", "Vendor", "Panel Store", "Testing the panel", null), Ct))
            .ReadAsync<AuthResponse>(Ct);
        Assert.Equal(nameof(VendorStatus.Pending), applied.User.VendorStatus);

        using (var pending = await factory.SignedInClientAsync(email, TestServices.DemoPassword, Ct))
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await pending.GetAsync("/api/vendor/products", Ct)).StatusCode);
        }

        using var admin = await factory.SignedInClientAsync(TestServices.AdminEmail, TestServices.AdminPassword, Ct);
        var metrics = await (await admin.GetAsync("/api/admin/metrics", Ct)).ReadAsync<AdminMetricsDto>(Ct);
        var vendorId = Assert.Single(metrics.PendingVendors, v => v.OwnerEmail == email).Id;

        var approved = await (await admin.PostAsync($"/api/admin/vendors/{vendorId}/approve", null, Ct)).ReadAsync<AdminVendorDto>(Ct);
        Assert.Equal(VendorStatus.Approved, approved.Status);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsync($"/api/admin/vendors/{vendorId}/reject", null, Ct)).StatusCode);

        using (var vendor = await factory.SignedInClientAsync(email, TestServices.DemoPassword, Ct))
        {
            Assert.Equal(HttpStatusCode.OK, (await vendor.GetAsync("/api/vendor/products", Ct)).StatusCode);
        }

        var suspended = await (await admin.PostAsync($"/api/admin/vendors/{vendorId}/suspend", null, Ct)).ReadAsync<AdminVendorDto>(Ct);
        Assert.Equal(VendorStatus.Suspended, suspended.Status);
        var listed = await (await admin.GetAsync("/api/admin/vendors?status=Suspended", Ct)).ReadAsync<PagedResult<AdminVendorDto>>(Ct);
        Assert.Contains(listed.Items, v => v.Id == vendorId);
        Assert.Equal(VendorStatus.Approved,
            (await (await admin.PostAsync($"/api/admin/vendors/{vendorId}/approve", null, Ct)).ReadAsync<AdminVendorDto>(Ct)).Status);
    }

    [Fact]
    public async Task VendorProductCrud_DetailsVariantsStockImagesSpecs_ThenDelete()
    {
        await using var factory = new ApiFactory(sql);
        using var vendor = await factory.SignedInClientAsync("vendor.tecnomundo@example.com", TestServices.DemoPassword, Ct);
        using var anonymous = factory.NewClient();
        var categories = await (await anonymous.GetAsync("/api/categories", Ct)).ReadAsync<List<CategoryNodeDto>>(Ct);
        var categoryId = categories[0].Children[0].Id;

        var created = await (await vendor.PostJsonAsync("/api/vendor/products", new CreateProductRequest(
            categoryId, "Panel Lamp", "Warm light", "Acme", new VariantRequest("PANEL-LAMP-1", null, "White", null, 1200.50m, 3), null, null), Ct))
            .ReadAsync<VendorProductDto>(Ct, HttpStatusCode.Created);
        var id = created.Id;

        var updated = await (await vendor.PutAsJsonAsync($"/api/vendor/products/{id}",
            new UpdateProductRequest(categoryId, "Panel Lamp XL", "Warmer light", "Acme", true), ApiFactory.Json, Ct)).ReadAsync<VendorProductDto>(Ct);
        Assert.Equal("Panel Lamp XL", updated.Name);
        Assert.Equal(created.Slug, updated.Slug);

        var variant = await (await vendor.PostJsonAsync($"/api/vendor/products/{id}/variants",
            new VariantRequest("panel-lamp-2", null, "Black", null, 1300m, 0), Ct)).ReadAsync<ProductVariantDto>(Ct, HttpStatusCode.Created);
        Assert.Equal("PANEL-LAMP-2", variant.Sku);
        var duplicateSku = await vendor.PostJsonAsync($"/api/vendor/products/{id}/variants", new VariantRequest("PANEL-LAMP-2", null, null, null, 1m, 0), Ct);
        Assert.Equal(HttpStatusCode.Conflict, duplicateSku.StatusCode);

        var restocked = await (await vendor.PatchAsJsonAsync($"/api/vendor/variants/{variant.Id}/stock", new UpdateStockRequest(7), ApiFactory.Json, Ct))
            .ReadAsync<ProductVariantDto>(Ct);
        Assert.Equal(7, restocked.Stock);
        var repriced = await (await vendor.PutAsJsonAsync($"/api/vendor/variants/{variant.Id}",
            new UpdateVariantRequest(null, "Matte black", null, 1350m, true), ApiFactory.Json, Ct)).ReadAsync<ProductVariantDto>(Ct);
        Assert.Equal(1350m, repriced.Price);

        var image = await (await vendor.PostJsonAsync($"/api/vendor/products/{id}/images",
            new ProductImageRequest("https://placehold.co/800x800?text=Lamp", "Lamp", true), Ct)).ReadAsync<ProductImageDto>(Ct, HttpStatusCode.Created);
        Assert.True(image.IsMain);
        var foreignHost = await vendor.PostJsonAsync($"/api/vendor/products/{id}/images",
            new ProductImageRequest("https://evil.example/lamp.png", "Lamp", false), Ct);
        Assert.Equal(HttpStatusCode.BadRequest, foreignHost.StatusCode);

        var specs = await (await vendor.PutAsJsonAsync($"/api/vendor/products/{id}/specifications",
            new ReplaceSpecificationsRequest([new("Power", "9 W"), new("Socket", "E27")]), ApiFactory.Json, Ct)).ReadAsync<VendorProductDto>(Ct);
        Assert.Equal(2, specs.Specifications.Count);

        var detail = await (await anonymous.GetAsync($"/api/products/{created.Slug}", Ct)).ReadAsync<ProductDetailDto>(Ct);
        Assert.Equal(2, detail.Variants.Count);
        Assert.Equal(image.Url, Assert.Single(detail.Images).Url);

        var withoutImage = await (await vendor.DeleteAsync($"/api/vendor/products/{id}/images/{image.Id}", Ct)).ReadAsync<VendorProductDto>(Ct);
        Assert.Empty(withoutImage.Images);

        var deleted = await (await vendor.DeleteAsync($"/api/vendor/products/{id}", Ct)).ReadAsync<DeleteProductResponse>(Ct);
        Assert.True(deleted.Deleted);
        Assert.Equal(HttpStatusCode.NotFound, (await vendor.GetAsync($"/api/vendor/products/{id}", Ct)).StatusCode);
    }

    [Fact]
    public async Task AdminCategoryCouponAndSettingsCrud()
    {
        await using var factory = new ApiFactory(sql);
        using var admin = await factory.SignedInClientAsync(TestServices.AdminEmail, TestServices.AdminPassword, Ct);

        var root = await (await admin.PostJsonAsync("/api/admin/categories", new CategoryRequest("Panel Root", null, 50), Ct))
            .ReadAsync<CategoryNodeDto>(Ct, HttpStatusCode.Created);
        var child = await (await admin.PostJsonAsync("/api/admin/categories", new CategoryRequest("Panel Child", root.Id, 0), Ct))
            .ReadAsync<CategoryNodeDto>(Ct, HttpStatusCode.Created);
        var renamed = await (await admin.PutAsJsonAsync($"/api/admin/categories/{child.Id}",
            new CategoryRequest("Panel Child Renamed", root.Id, 1), ApiFactory.Json, Ct)).ReadAsync<CategoryNodeDto>(Ct);
        Assert.Equal("panel-child-renamed", renamed.Slug);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/admin/categories/{root.Id}", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/categories/{child.Id}", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/categories/{root.Id}", Ct)).StatusCode);

        var start = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        var coupon = await (await admin.PostJsonAsync("/api/admin/coupons",
            new CouponRequest("panel-15", CouponType.Percentage, 15m, null, start, start.AddDays(31), 10, true), Ct))
            .ReadAsync<CouponDto>(Ct, HttpStatusCode.Created);
        Assert.Equal("PANEL-15", coupon.Code);
        var edited = await (await admin.PutAsJsonAsync($"/api/admin/coupons/{coupon.Id}",
            new CouponRequest("PANEL-15", CouponType.FixedAmount, 500m, 2000m, start, start.AddDays(60), null, false), ApiFactory.Json, Ct))
            .ReadAsync<CouponDto>(Ct);
        Assert.Equal(CouponType.FixedAmount, edited.Type);
        Assert.False(edited.IsActive);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/admin/coupons/{coupon.Id}", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/admin/coupons/{coupon.Id}", Ct)).StatusCode);

        var settings = await (await admin.GetAsync("/api/admin/settings", Ct)).ReadAsync<StoreSettingsDto>(Ct);
        var changed = settings with { UsdToDopRate = 64.25m, ShippingFeePerVendor = 300m };
        await (await admin.PutAsJsonAsync("/api/admin/settings", changed, ApiFactory.Json, Ct)).ReadAsync<StoreSettingsDto>(Ct);
        using var anonymous = factory.NewClient();
        var publicSettings = await (await anonymous.GetAsync("/api/settings/public", Ct)).ReadAsync<StoreSettingsDto>(Ct);
        Assert.Equal(64.25m, publicSettings.UsdToDopRate);
        Assert.Equal(300m, publicSettings.ShippingFeePerVendor);
        var invalid = await admin.PutAsJsonAsync("/api/admin/settings", settings with { TaxRate = 1.5m }, ApiFactory.Json, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }
}
