using PocketStore.Domain.Entities;
using PocketStore.Domain.Exceptions;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Tests.Entities;

public class ProductTests
{
    [Fact]
    public void New_product_is_active_with_its_first_variant_and_default_rating()
    {
        var product = CreateProduct();

        Assert.True(product.IsActive);
        Assert.Equal("auriculares-inalambricos", product.Slug);
        var variant = Assert.Single(product.Variants);
        Assert.Equal("AUR-001-BLK", variant.Sku);
        Assert.Equal(product.Id, variant.ProductId);
        Assert.Equal(0m, product.AverageRating);
        Assert.Equal(0, product.ReviewCount);
    }

    [Fact]
    public void Duplicate_sku_in_product_is_rejected()
    {
        var product = CreateProduct();

        Assert.Throws<DomainValidationException>(() => product.AddVariant(new VariantSpec("aur-001-blk", null, "White", null, 10m, 1)));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(10.001, 1)]
    [InlineData(10, -1)]
    public void Invalid_price_or_stock_is_rejected(decimal price, int stock)
    {
        var product = CreateProduct();

        Assert.Throws<DomainValidationException>(() => product.AddVariant(new VariantSpec("NEW", null, null, null, price, stock)));
    }

    [Fact]
    public void First_image_is_main_and_removing_main_promotes_the_next()
    {
        var product = CreateProduct();
        var first = product.AddImage("https://placehold.co/800x800?text=1", "Front");
        var second = product.AddImage("https://placehold.co/800x800?text=2", "Back");

        Assert.True(first.IsMain);
        Assert.False(second.IsMain);

        product.SetMainImage(second.Id);
        Assert.Same(second, product.GetMainImage());
        Assert.False(first.IsMain);

        product.RemoveImage(second.Id);
        Assert.True(first.IsMain);
        Assert.Equal(0, first.SortOrder);
    }

    [Fact]
    public void Specification_keys_must_be_unique()
    {
        var product = CreateProduct();

        Assert.Throws<DomainValidationException>(() => product.ReplaceSpecifications(
            [new("Weight", "1 kg"), new("weight", "2 kg")]));
    }

    [Fact]
    public void Stock_cannot_go_negative()
    {
        var variant = CreateProduct().Variants.Single();

        var ex = Assert.Throws<InsufficientStockException>(() => variant.DecreaseStock(6));
        Assert.Equal(5, ex.Available);

        variant.DecreaseStock(5);
        Assert.Equal(0, variant.Stock);
        variant.IncreaseStock(2);
        Assert.Equal(2, variant.Stock);
    }

    [Fact]
    public void Variant_label_joins_present_options()
    {
        var product = CreateProduct();
        var plain = product.AddVariant(new VariantSpec("PLAIN", null, null, null, 10m, 1));

        Assert.Equal("Black", product.Variants.First().GetLabel());
        Assert.Equal("Default", plain.GetLabel());
    }

    private static Product CreateProduct() => Product.Create(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Auriculares Inalámbricos",
        "Bluetooth headphones.",
        "Acme",
        new VariantSpec(" aur-001-blk ", null, "Black", null, 2499.99m, 5));
}
