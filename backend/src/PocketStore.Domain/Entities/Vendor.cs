using PocketStore.Domain.Common;
using PocketStore.Domain.Enums;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;

namespace PocketStore.Domain.Entities;

/// <summary>A seller store owned by one user. Only approved vendors can manage products and appear in the catalog.</summary>
public sealed class Vendor : Entity
{
    /// <summary>Maximum store name length.</summary>
    public const int StoreNameMaxLength = 120;

    /// <summary>Maximum description length.</summary>
    public const int DescriptionMaxLength = 2000;

    /// <summary>Maximum URL length.</summary>
    public const int UrlMaxLength = 2048;

    private Vendor()
    {
        StoreName = Slug = Description = string.Empty;
    }

    /// <summary>Gets the owner user id (1:1).</summary>
    public Guid UserId { get; private set; }

    /// <summary>Gets the public store name.</summary>
    public string StoreName { get; private set; }

    /// <summary>Gets the unique URL slug.</summary>
    public string Slug { get; private set; }

    /// <summary>Gets the store description.</summary>
    public string Description { get; private set; }

    /// <summary>Gets the optional logo URL (validated against the image host allowlist by the application).</summary>
    public string? LogoUrl { get; private set; }

    /// <summary>Gets the application status.</summary>
    public VendorStatus Status { get; private set; }

    /// <summary>Gets the UTC instant of the latest approval.</summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>Gets a value indicating whether the vendor may sell.</summary>
    public bool IsApproved => Status == VendorStatus.Approved;

    /// <summary>Creates a pending vendor application.</summary>
    /// <param name="userId">Applicant user id.</param>
    /// <param name="storeName">Store name.</param>
    /// <param name="description">Store description.</param>
    /// <param name="logoUrl">Optional logo URL.</param>
    /// <param name="slug">Optional slug; derived from the store name when omitted.</param>
    /// <returns>The vendor in <see cref="VendorStatus.Pending"/>.</returns>
    public static Vendor Apply(Guid userId, string storeName, string description, string? logoUrl, string? slug = null)
    {
        var vendor = new Vendor { UserId = Guard.NotEmpty(userId, nameof(UserId)), Status = VendorStatus.Pending };
        vendor.UpdateProfile(storeName, description, logoUrl);
        vendor.Slug = SlugNormalizer.Normalize(string.IsNullOrWhiteSpace(slug) ? vendor.StoreName : slug);
        return vendor;
    }

    /// <summary>Updates the public profile; the slug stays stable to keep links valid.</summary>
    /// <param name="storeName">Store name.</param>
    /// <param name="description">Store description.</param>
    /// <param name="logoUrl">Optional logo URL.</param>
    public void UpdateProfile(string storeName, string description, string? logoUrl)
    {
        StoreName = Guard.Required(storeName, nameof(StoreName), StoreNameMaxLength);
        Description = Guard.Required(description, nameof(Description), DescriptionMaxLength);
        LogoUrl = Guard.Optional(logoUrl, nameof(LogoUrl), UrlMaxLength);
    }

    /// <summary>Approves a pending application or reinstates a suspended vendor.</summary>
    /// <param name="utcNow">Current UTC instant.</param>
    /// <exception cref="InvalidStatusTransitionException">The vendor is approved or rejected.</exception>
    public void Approve(DateTime utcNow)
    {
        MoveTo(VendorStatus.Approved, VendorStatus.Pending, VendorStatus.Suspended);
        ApprovedAt = utcNow;
    }

    /// <summary>Rejects a pending application.</summary>
    /// <exception cref="InvalidStatusTransitionException">The vendor is not pending.</exception>
    public void Reject() => MoveTo(VendorStatus.Rejected, VendorStatus.Pending);

    /// <summary>Suspends an approved vendor.</summary>
    /// <exception cref="InvalidStatusTransitionException">The vendor is not approved.</exception>
    public void Suspend() => MoveTo(VendorStatus.Suspended, VendorStatus.Approved);

    private void MoveTo(VendorStatus target, params VendorStatus[] allowedFrom)
    {
        if (!allowedFrom.Contains(Status))
        {
            throw new InvalidStatusTransitionException(nameof(Vendor), Status.ToString(), target.ToString());
        }

        Status = target;
    }
}
