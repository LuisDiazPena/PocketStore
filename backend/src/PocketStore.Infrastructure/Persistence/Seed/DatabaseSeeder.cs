using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Security;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Services;
using PocketStore.Infrastructure.Identity;

namespace PocketStore.Infrastructure.Persistence.Seed;

/// <summary>
/// Idempotent seeder: every step looks up its natural key (role name, email, slug, code, singleton id)
/// before inserting, so running it repeatedly never creates duplicates.
/// </summary>
/// <param name="db">Database context.</param>
/// <param name="userManager">Identity user manager (applies password and uniqueness rules).</param>
/// <param name="roleManager">Identity role manager.</param>
/// <param name="options">Seed configuration.</param>
/// <param name="clock">Current time source.</param>
/// <param name="logger">Logger; never receives passwords.</param>
public sealed class DatabaseSeeder(
    PocketStoreDbContext db,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IOptions<SeedOptions> options,
    IClock clock,
    ILogger<DatabaseSeeder> logger)
{
    private readonly SeedOptions _options = options.Value;

    /// <summary>
    /// Seeds roles, store settings, categories, the welcome coupon, the admin (when configured) and demo data (when enabled).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when seeding is done.</returns>
    /// <exception cref="InvalidOperationException">Identity rejected a configured account (for example, a weak password).</exception>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await SeedRolesAsync(cancellationToken);
        await SeedStoreSettingsAsync(cancellationToken);
        await SeedCategoriesAsync(cancellationToken);
        await SeedWelcomeCouponAsync(cancellationToken);
        await SeedAdminAsync(cancellationToken);

        if (!_options.DemoData)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_options.DemoPassword))
        {
            logger.LogWarning("Seed:DemoData is enabled but Seed:DemoPassword is not set; demo data skipped.");
            return;
        }

        await SeedDemoAsync(_options.DemoPassword, cancellationToken);
    }

    private async Task SeedRolesAsync(CancellationToken cancellationToken)
    {
        foreach (var role in RoleNames.All)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!await roleManager.RoleExistsAsync(role))
            {
                EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole<Guid>(role) { Id = Guid.CreateVersion7() }), role);
            }
        }
    }

    private async Task SeedStoreSettingsAsync(CancellationToken cancellationToken)
    {
        if (!await db.StoreSettings.AnyAsync(s => s.Id == StoreSettings.SingletonId, cancellationToken))
        {
            db.StoreSettings.Add(StoreSettings.CreateDefault(ReferenceData.UsdToDopRate));
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SeedCategoriesAsync(CancellationToken cancellationToken)
    {
        // Loading the whole (small) tree lets EF fix up Parent/Children so the domain depth rules see real ancestors.
        var bySlug = (await db.Categories.ToListAsync(cancellationToken)).ToDictionary(c => c.Slug);
        var rootOrder = 0;
        foreach (var (rootName, children) in ReferenceData.Categories)
        {
            var root = GetOrAddCategory(bySlug, rootName, null, rootOrder++);
            var childOrder = 0;
            foreach (var childName in children)
            {
                GetOrAddCategory(bySlug, childName, root, childOrder++);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private Category GetOrAddCategory(Dictionary<string, Category> bySlug, string name, Category? parent, int sortOrder)
    {
        var slug = SlugNormalizer.Normalize(name);
        if (bySlug.TryGetValue(slug, out var existing))
        {
            return existing;
        }

        var category = Category.Create(name, parent, sortOrder);
        db.Categories.Add(category);
        bySlug.Add(category.Slug, category);
        return category;
    }

    private async Task SeedWelcomeCouponAsync(CancellationToken cancellationToken)
    {
        var welcome = ReferenceData.Welcome;
        if (!await db.Coupons.AnyAsync(c => c.Code == welcome.Code, cancellationToken))
        {
            db.Coupons.Add(Coupon.Create(
                welcome.Code, welcome.Type, welcome.Value, null, welcome.StartsAt, welcome.ExpiresAt, welcome.UsageLimit));
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SeedAdminAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.AdminEmail) || string.IsNullOrWhiteSpace(_options.AdminPassword))
        {
            logger.LogInformation("Seed:AdminEmail/Seed:AdminPassword not set; admin account not seeded.");
            return;
        }

        cancellationToken.ThrowIfCancellationRequested();
        await EnsureUserAsync(_options.AdminEmail, "Admin", "PocketStore", _options.AdminPassword, RoleNames.Admin);
    }

    private async Task SeedDemoAsync(string password, CancellationToken cancellationToken)
    {
        var vendorIds = new Dictionary<string, Guid>();
        foreach (var demo in DemoCatalog.Vendors)
        {
            var user = await EnsureUserAsync(demo.Email, demo.FirstName, demo.LastName, password, RoleNames.Vendor);
            var vendor = await db.Vendors.SingleOrDefaultAsync(v => v.UserId == user.Id, cancellationToken);
            if (vendor is null)
            {
                vendor = Vendor.Apply(user.Id, demo.StoreName, demo.Description, null);
                vendor.Approve(clock.UtcNow);
                db.Vendors.Add(vendor);
            }

            vendorIds[demo.Key] = vendor.Id;
        }

        var customer = DemoCatalog.Customer;
        var customerUser = await EnsureUserAsync(customer.Email, customer.FirstName, customer.LastName, password, RoleNames.Customer);
        if (!await db.Addresses.AnyAsync(a => a.UserId == customerUser.Id, cancellationToken))
        {
            db.Addresses.Add(Address.Create(customerUser.Id, customer.Address, isDefault: true));
        }

        await SeedDemoProductsAsync(vendorIds, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedDemoProductsAsync(Dictionary<string, Guid> vendorIds, CancellationToken cancellationToken)
    {
        var categoryIds = await db.Categories.ToDictionaryAsync(c => c.Slug, c => c.Id, cancellationToken);
        var existingSlugs = (await db.Products.Select(p => p.Slug).ToListAsync(cancellationToken)).ToHashSet();

        foreach (var demo in DemoCatalog.Products)
        {
            if (existingSlugs.Contains(SlugNormalizer.Normalize(demo.Name)))
            {
                continue;
            }

            var product = Product.Create(
                vendorIds[demo.VendorKey],
                categoryIds[SlugNormalizer.Normalize(demo.CategoryName)],
                demo.Name,
                demo.Description,
                demo.Brand,
                demo.Variants[0]);
            foreach (var variant in demo.Variants.Skip(1))
            {
                product.AddVariant(variant);
            }

            foreach (var imageId in demo.ImageIds)
            {
                product.AddImage(DemoCatalog.ImageUrl(imageId), demo.Name);
            }

            product.ReplaceSpecifications(demo.Specifications.Select(s => KeyValuePair.Create(s.Key, s.Value)));
            db.Products.Add(product);
        }
    }

    private async Task<ApplicationUser> EnsureUserAsync(string email, string firstName, string lastName, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
            };
            EnsureSucceeded(await userManager.CreateAsync(user, password), email);
            logger.LogInformation("Seeded {Role} account {Email}.", role, email);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            EnsureSucceeded(await userManager.AddToRoleAsync(user, role), email);
        }

        return user;
    }

    private static void EnsureSucceeded(IdentityResult result, string subject)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Seeding '{subject}' failed: {errors}");
        }
    }
}
