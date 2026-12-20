using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="ICategoryRepository"/>.</summary>
internal sealed class CategoryRepository(PocketStoreDbContext db) : ICategoryRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Category>> ListAllAsync(CancellationToken cancellationToken) =>
        await db.Categories.ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<bool> HasProductsAsync(Guid categoryId, CancellationToken cancellationToken) =>
        db.Products.AnyAsync(p => p.CategoryId == categoryId, cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken) =>
        db.Categories.AnyAsync(c => c.Id == categoryId, cancellationToken);

    /// <inheritdoc />
    public void Add(Category category) => db.Categories.Add(category);

    /// <inheritdoc />
    public void Remove(Category category) => db.Categories.Remove(category);
}
