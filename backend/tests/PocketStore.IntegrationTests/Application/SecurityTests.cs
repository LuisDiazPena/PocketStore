using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;

namespace PocketStore.IntegrationTests.Application;

public sealed class SecurityTests(SqlServerFixture sql)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task VendorA_CannotModifyVendorBProduct_GetsNotFound()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var variants = await app.PurchasableVariantsAsync();
        var vendorA = variants.First().VendorId;
        var target = variants.First(v => v.VendorId != vendorA);
        var nameBefore = await app.DbAsync(db => db.Products.Where(p => p.Id == target.ProductId).Select(p => p.Name).SingleAsync(Ct));

        await app.RunAsync(async sp =>
        {
            var service = sp.GetRequiredService<VendorProductService>();
            await Assert.ThrowsAsync<NotFoundException>(() => service.UpdateAsync(
                vendorA,
                target.ProductId,
                new UpdateProductRequest(Guid.NewGuid(), "Hijacked", "Hijacked", "Hijacked", false),
                Ct));
            await Assert.ThrowsAsync<NotFoundException>(() => service.UpdateStockAsync(vendorA, target.VariantId, new UpdateStockRequest(0), Ct));
            await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteAsync(vendorA, target.ProductId, Ct));
            await Assert.ThrowsAsync<NotFoundException>(() => service.GetAsync(vendorA, target.ProductId, Ct));
        });

        Assert.Equal(nameBefore, await app.DbAsync(db => db.Products.Where(p => p.Id == target.ProductId).Select(p => p.Name).SingleAsync(Ct)));
        Assert.True(await app.StockAsync(target.VariantId) > 0);
    }

    [Fact]
    public async Task RefreshTokenReuse_RevokesWholeFamily()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        var login = await app.RunAsync(sp => sp.GetRequiredService<AuthService>()
            .LoginAsync(new LoginRequest(TestApp.DemoCustomerEmail, TestServices.DemoPassword), "127.0.0.1", Ct));

        var rotated = await app.RunAsync(sp => sp.GetRequiredService<AuthService>().RefreshAsync(login.RefreshToken, "127.0.0.1", Ct));
        Assert.NotEqual(login.RefreshToken, rotated.RefreshToken);
        Assert.False(string.IsNullOrEmpty(rotated.AccessToken));

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            app.RunAsync(sp => sp.GetRequiredService<AuthService>().RefreshAsync(login.RefreshToken, "127.0.0.1", Ct)));
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            app.RunAsync(sp => sp.GetRequiredService<AuthService>().RefreshAsync(rotated.RefreshToken, "127.0.0.1", Ct)));

        var tokens = await app.DbAsync(db => db.RefreshTokens.Where(t => t.UserId == login.User.Id).ToListAsync(Ct));
        Assert.Equal(2, tokens.Count);
        Assert.Single(tokens.Select(t => t.FamilyId).Distinct());
        Assert.All(tokens, t => Assert.NotNull(t.RevokedAt));
    }

    [Fact]
    public async Task Login_FiveFailures_LocksTheAccount()
    {
        await using var app = await TestApp.StartAsync(sql, Ct);
        for (var i = 0; i < 5; i++)
        {
            await Assert.ThrowsAsync<UnauthorizedException>(() => app.RunAsync(sp => sp.GetRequiredService<AuthService>()
                .LoginAsync(new LoginRequest(TestApp.DemoCustomerEmail, "Wrong-Pass-2026"), null, Ct)));
        }

        var locked = await Assert.ThrowsAsync<UnauthorizedException>(() => app.RunAsync(sp => sp.GetRequiredService<AuthService>()
            .LoginAsync(new LoginRequest(TestApp.DemoCustomerEmail, TestServices.DemoPassword), null, Ct)));
        Assert.Contains("locked", locked.Message, StringComparison.OrdinalIgnoreCase);
    }
}
