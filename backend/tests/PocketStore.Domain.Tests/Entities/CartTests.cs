using PocketStore.Domain.Entities;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Tests.Entities;

public class CartTests
{
    private readonly Guid _variant = Guid.NewGuid();

    [Fact]
    public void Adding_the_same_variant_accumulates_quantity()
    {
        var cart = Cart.Create(Guid.NewGuid());

        cart.AddItem(_variant, 2);
        cart.AddItem(_variant, 3);

        Assert.Equal(5, Assert.Single(cart.Items).Quantity);
    }

    [Fact]
    public void Quantity_above_limit_is_rejected()
    {
        var cart = Cart.Create(Guid.NewGuid());
        cart.AddItem(_variant, Cart.MaxQuantityPerItem);

        Assert.Throws<DomainValidationException>(() => cart.AddItem(_variant, 1));
    }

    [Fact]
    public void Merge_sums_quantities_caps_them_and_ignores_invalid_lines()
    {
        var other = Guid.NewGuid();
        var cart = Cart.Create(Guid.NewGuid());
        cart.AddItem(_variant, 90);

        cart.Merge([new CartLine(_variant, 20), new CartLine(other, 1), new CartLine(Guid.NewGuid(), 0)]);

        Assert.Equal(2, cart.Items.Count);
        Assert.Equal(Cart.MaxQuantityPerItem, cart.Items.Single(i => i.VariantId == _variant).Quantity);
        Assert.Equal(1, cart.Items.Single(i => i.VariantId == other).Quantity);
    }

    [Fact]
    public void Remove_and_clear_empty_the_cart()
    {
        var cart = Cart.Create(Guid.NewGuid());
        cart.AddItem(_variant, 1);
        cart.AddItem(Guid.NewGuid(), 1);

        cart.RemoveItem(_variant);
        Assert.Single(cart.Items);

        cart.Clear();
        Assert.Empty(cart.Items);
    }
}
