using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PocketStore.Domain.Entities;
using PocketStore.Infrastructure.Identity;

namespace PocketStore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Cart"/> and its items.
/// </summary>
public sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.HasOne<ApplicationUser>().WithOne().HasForeignKey<Cart>(c => c.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => c.UserId).IsUnique();

        builder.HasMany(c => c.Items).WithOne().HasForeignKey(i => i.CartId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(c => c.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
