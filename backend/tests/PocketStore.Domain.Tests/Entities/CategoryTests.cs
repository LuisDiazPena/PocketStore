using PocketStore.Domain.Entities;
using PocketStore.Domain.Exceptions;

namespace PocketStore.Domain.Tests.Entities;

public class CategoryTests
{
    [Fact]
    public void Tree_allows_three_levels()
    {
        var root = Category.Create("Electrónica", null);
        var child = Category.Create("Audio", root);
        var leaf = Category.Create("Auriculares", child);

        Assert.Equal("electronica", root.Slug);
        Assert.Equal(3, leaf.GetDepth());
        Assert.Equal(root.Id, child.ParentId);
        Assert.Contains(child, root.Children);
        Assert.Equal(3, root.GetSubtreeHeight());
    }

    [Fact]
    public void Fourth_level_is_rejected()
    {
        var leaf = Category.Create("C", Category.Create("B", Category.Create("A", null)));

        Assert.Throws<DomainValidationException>(() => Category.Create("D", leaf));
    }

    [Fact]
    public void Moving_under_a_descendant_is_rejected()
    {
        var root = Category.Create("A", null);
        var child = Category.Create("B", root);

        Assert.Throws<DomainValidationException>(() => root.MoveTo(child));
    }

    [Fact]
    public void Moving_a_subtree_that_would_exceed_max_depth_is_rejected()
    {
        var target = Category.Create("Y", Category.Create("X", null));
        var subtree = Category.Create("A", null);
        Category.Create("B", subtree);

        Assert.Throws<DomainValidationException>(() => subtree.MoveTo(target));
    }

    [Fact]
    public void Moving_detaches_from_the_previous_parent()
    {
        var oldParent = Category.Create("Old", null);
        var newParent = Category.Create("New", null);
        var node = Category.Create("Node", oldParent);

        node.MoveTo(newParent);

        Assert.Empty(oldParent.Children);
        Assert.Equal(newParent.Id, node.ParentId);
    }
}
