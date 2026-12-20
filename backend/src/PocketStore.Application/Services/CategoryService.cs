using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Services;

/// <summary>Category tree reads (public) and CRUD (admin).</summary>
public sealed class CategoryService(ICategoryRepository categories, IUnitOfWork unitOfWork)
{
    /// <summary>Gets the whole category tree.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Root nodes with children.</returns>
    public async Task<IReadOnlyList<CategoryNodeDto>> GetTreeAsync(CancellationToken cancellationToken) =>
        (await categories.ListAllAsync(cancellationToken)).ToTree();

    /// <summary>Creates a category (max depth 3).</summary>
    /// <param name="request">Category data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The new node.</returns>
    /// <exception cref="RequestValidationException">The parent does not exist.</exception>
    /// <exception cref="ConflictException">The slug is taken.</exception>
    public async Task<CategoryNodeDto> CreateAsync(CategoryRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var all = await categories.ListAllAsync(cancellationToken);
        var category = Category.Create(request.Name, FindParent(all, request.ParentId), request.SortOrder);
        categories.Add(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToNode(category);
    }

    /// <summary>Renames, moves or reorders a category; the slug follows the name (D-012).</summary>
    /// <param name="id">Category id.</param>
    /// <param name="request">Category data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated node.</returns>
    /// <exception cref="NotFoundException">The category does not exist.</exception>
    public async Task<CategoryNodeDto> UpdateAsync(Guid id, CategoryRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var all = await categories.ListAllAsync(cancellationToken);
        var category = all.FirstOrDefault(c => c.Id == id) ?? throw new NotFoundException("Category");
        category.Rename(request.Name);
        category.SetSortOrder(request.SortOrder);
        if (category.ParentId != request.ParentId)
        {
            category.MoveTo(FindParent(all, request.ParentId));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToNode(category);
    }

    /// <summary>Deletes a leaf category that no product uses.</summary>
    /// <param name="id">Category id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when deleted.</returns>
    /// <exception cref="NotFoundException">The category does not exist.</exception>
    /// <exception cref="ConflictException">It has children or products.</exception>
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var all = await categories.ListAllAsync(cancellationToken);
        var category = all.FirstOrDefault(c => c.Id == id) ?? throw new NotFoundException("Category");
        if (category.Children.Count > 0 || await categories.HasProductsAsync(id, cancellationToken))
        {
            throw new ConflictException("Only empty categories without subcategories can be deleted.");
        }

        categories.Remove(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static Category? FindParent(IReadOnlyList<Category> all, Guid? parentId) => parentId is null
        ? null
        : all.FirstOrDefault(c => c.Id == parentId) ?? throw new RequestValidationException(nameof(CategoryRequest.ParentId), "The parent category does not exist.");

    private static CategoryNodeDto ToNode(Category category) => new(
        category.Id,
        category.Name,
        category.Slug,
        category.ParentId,
        category.SortOrder,
        category.Children.OrderBy(c => c.SortOrder).ThenBy(c => c.Name, StringComparer.Ordinal).Select(ToNode).ToList());
}
