using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Services;
using PocketStore.Infrastructure.Identity;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Vendor"/>.
/// </summary>
public sealed class VendorConfiguration : IEntityTypeConfiguration<Vendor>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.Property(v => v.StoreName).HasMaxLength(Vendor.StoreNameMaxLength);
        builder.Property(v => v.Slug).HasMaxLength(SlugNormalizer.MaxLength);
        builder.Property(v => v.Description).HasMaxLength(Vendor.DescriptionMaxLength);
        builder.Property(v => v.LogoUrl).HasMaxLength(Vendor.UrlMaxLength);
        builder.Ignore(v => v.IsApproved);

        builder.HasOne<ApplicationUser>().WithOne().HasForeignKey<Vendor>(v => v.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(v => v.UserId).IsUnique();
        builder.HasIndex(v => v.Slug).IsUnique();
        builder.HasIndex(v => v.Status);
    }
}
