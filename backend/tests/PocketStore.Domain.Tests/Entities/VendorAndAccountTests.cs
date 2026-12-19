using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Tests.Entities;

public class VendorAndAccountTests
{
    private static readonly DateTime Now = new(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Vendor_application_lifecycle()
    {
        var vendor = Vendor.Apply(Guid.NewGuid(), "Tienda Ñoña", "Gadgets.", null);
        Assert.Equal(VendorStatus.Pending, vendor.Status);
        Assert.Equal("tienda-nona", vendor.Slug);

        vendor.Approve(Now);
        Assert.True(vendor.IsApproved);
        Assert.Equal(Now, vendor.ApprovedAt);

        vendor.Suspend();
        Assert.False(vendor.IsApproved);

        vendor.Approve(Now);
        Assert.Equal(VendorStatus.Approved, vendor.Status);
        Assert.Throws<InvalidStatusTransitionException>(vendor.Reject);
    }

    [Fact]
    public void Rejected_vendor_cannot_be_approved()
    {
        var vendor = Vendor.Apply(Guid.NewGuid(), "Store", "Desc.", null);
        vendor.Reject();

        Assert.Throws<InvalidStatusTransitionException>(() => vendor.Approve(Now));
    }

    [Fact]
    public void Refresh_token_is_active_until_expired_or_revoked()
    {
        var token = RefreshToken.Issue(Guid.NewGuid(), new string('a', 64), Guid.NewGuid(), Now.AddDays(7), "127.0.0.1");

        Assert.True(token.IsActive(Now));
        Assert.False(token.IsActive(Now.AddDays(7)));

        token.Revoke(Now, new string('b', 64));
        token.Revoke(Now.AddHours(1));

        Assert.False(token.IsActive(Now));
        Assert.Equal(Now, token.RevokedAt);
        Assert.Equal(new string('b', 64), token.ReplacedByHash);
    }

    [Fact]
    public void Address_defaults_country_and_produces_snapshot()
    {
        var details = ShippingAddress.Create("Ana", "809-555-0101", "Calle 1", " ", "Santiago", "Santiago", null, null);
        var address = Address.Create(Guid.NewGuid(), details, isDefault: true);

        Assert.Equal("DO", address.Country);
        Assert.Null(address.Line2);
        Assert.Equal(details, address.ToShippingAddress());
    }

    [Fact]
    public void Invalid_country_is_rejected()
    {
        Assert.Throws<DomainValidationException>(() =>
            ShippingAddress.Create("Ana", "809", "Calle 1", null, "Santiago", "Santiago", null, "D1"));
    }

    [Fact]
    public void Store_settings_have_spec_defaults_and_validate_ranges()
    {
        var settings = StoreSettings.CreateDefault(60.5m);

        Assert.Equal(StoreSettings.SingletonId, settings.Id);
        Assert.Equal(new(0.18m, 250.00m, 3000.00m), settings.ToPricingSettings());
        Assert.Throws<DomainValidationException>(() => settings.Update(1m, 250m, 3000m, 60m));
        Assert.Throws<DomainValidationException>(() => settings.Update(0.18m, 250m, 3000m, 0m));
    }

    [Fact]
    public void Review_is_pending_and_moderated_once()
    {
        var review = Review.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 5, "Great", "Works well.");
        Assert.Equal(ReviewStatus.Pending, review.Status);

        review.Approve();
        Assert.Throws<InvalidStatusTransitionException>(review.Reject);
        Assert.Throws<DomainValidationException>(() => Review.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 6, "T", "B"));
    }
}
