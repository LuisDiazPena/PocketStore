using PocketStore.Domain.Entities;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Category persistence. The tree is small, so it is always loaded whole.</summary>
public interface ICategoryRepository
{
    /// <summary>Loads every category, tracked, with parent/children fixed up.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>All categories.</returns>
    Task<IReadOnlyList<Category>> ListAllAsync(CancellationToken cancellationToken);

    /// <summary>Checks whether any product uses the category.</summary>
    /// <param name="categoryId">Category id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="true"/> if products reference it.</returns>
    Task<bool> HasProductsAsync(Guid categoryId, CancellationToken cancellationToken);

    /// <summary>Checks whether a category exists.</summary>
    /// <param name="categoryId">Category id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="true"/> if it exists.</returns>
    Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken);

    /// <summary>Tracks a new category.</summary>
    /// <param name="category">The category.</param>
    void Add(Category category);

    /// <summary>Marks a category for deletion.</summary>
    /// <param name="category">The category.</param>
    void Remove(Category category);
}
