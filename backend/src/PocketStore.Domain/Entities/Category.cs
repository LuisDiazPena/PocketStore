using PocketStore.Domain.Common;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;

namespace PocketStore.Domain.Entities;

/// <summary>A node of the category tree (max depth <see cref="MaxDepth"/>).</summary>
public sealed class Category : Entity
{
    /// <summary>Maximum tree depth; roots have depth 1.</summary>
    public const int MaxDepth = 3;

    /// <summary>Maximum name length.</summary>
    public const int NameMaxLength = 100;

    private readonly List<Category> _children = [];

    private Category()
    {
        Name = Slug = string.Empty;
    }

    /// <summary>Gets the display name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the unique URL slug.</summary>
    public string Slug { get; private set; }

    /// <summary>Gets the parent id; <see langword="null"/> for roots.</summary>
    public Guid? ParentId { get; private set; }

    /// <summary>Gets the parent node, when loaded.</summary>
    public Category? Parent { get; private set; }

    /// <summary>Gets the child nodes, when loaded.</summary>
    public IReadOnlyCollection<Category> Children => _children.AsReadOnly();

    /// <summary>Gets the ordering among siblings.</summary>
    public int SortOrder { get; private set; }

    /// <summary>Creates a category.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="parent">Parent node with its ancestors loaded, or <see langword="null"/> for a root.</param>
    /// <param name="sortOrder">Ordering among siblings.</param>
    /// <param name="slug">Optional slug; derived from the name when omitted.</param>
    /// <returns>The category.</returns>
    /// <exception cref="DomainValidationException">The parent is already at maximum depth.</exception>
    public static Category Create(string name, Category? parent, int sortOrder = 0, string? slug = null)
    {
        var category = new Category();
        category.Rename(name, slug);
        category.SortOrder = sortOrder;
        category.MoveTo(parent);
        return category;
    }

    /// <summary>Changes the name and slug.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="slug">Optional slug; derived from the name when omitted.</param>
    public void Rename(string name, string? slug = null)
    {
        Name = Guard.Required(name, nameof(Name), NameMaxLength);
        Slug = SlugNormalizer.Normalize(string.IsNullOrWhiteSpace(slug) ? Name : slug);
    }

    /// <summary>Changes the ordering among siblings.</summary>
    /// <param name="sortOrder">New order.</param>
    public void SetSortOrder(int sortOrder) => SortOrder = sortOrder;

    /// <summary>Moves the node (with its subtree) under another parent.</summary>
    /// <param name="newParent">New parent with ancestors loaded, or <see langword="null"/> to make it a root. Children of this node must be loaded.</param>
    /// <exception cref="DomainValidationException">The move creates a cycle or exceeds <see cref="MaxDepth"/>.</exception>
    public void MoveTo(Category? newParent)
    {
        for (var ancestor = newParent; ancestor is not null; ancestor = ancestor.Parent)
        {
            if (ancestor == this || ancestor.Id == Id)
            {
                throw new DomainValidationException("A category cannot be moved under itself or its descendants.");
            }
        }

        if ((newParent?.GetDepth() ?? 0) + GetSubtreeHeight() > MaxDepth)
        {
            throw new DomainValidationException($"Categories cannot be nested more than {MaxDepth} levels.");
        }

        Parent?._children.Remove(this);
        Parent = newParent;
        ParentId = newParent?.Id;
        newParent?._children.Add(this);
    }

    /// <summary>Gets the depth of this node (root = 1). Requires ancestors to be loaded.</summary>
    /// <returns>The depth.</returns>
    public int GetDepth()
    {
        var depth = 1;
        for (var ancestor = Parent; ancestor is not null; ancestor = ancestor.Parent)
        {
            depth++;
        }

        return depth;
    }

    /// <summary>Gets the number of levels from this node to its deepest descendant (leaf = 1). Requires children to be loaded.</summary>
    /// <returns>The subtree height.</returns>
    public int GetSubtreeHeight() => 1 + (_children.Count == 0 ? 0 : _children.Max(c => c.GetSubtreeHeight()));
}
