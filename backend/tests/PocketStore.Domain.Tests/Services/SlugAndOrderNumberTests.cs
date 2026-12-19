using PocketStore.Domain.Exceptions;
using PocketStore.Domain.Services;

namespace PocketStore.Domain.Tests.Services;

public class SlugAndOrderNumberTests
{
    [Theory]
    [InlineData("Niño Café  Ñandú!", "nino-cafe-nandu")]
    [InlineData("  --Hello, World--  ", "hello-world")]
    [InlineData("iPhone 15 Pro", "iphone-15-pro")]
    public void Slugs_are_lowercase_ascii_with_single_hyphens(string input, string expected)
    {
        Assert.Equal(expected, SlugNormalizer.Normalize(input));
    }

    [Fact]
    public void Slug_without_letters_or_digits_is_rejected()
    {
        Assert.Throws<DomainValidationException>(() => SlugNormalizer.Normalize("¡¿?!"));
    }

    [Fact]
    public void Order_number_has_expected_format()
    {
        var number = OrderNumberGenerator.Generate(new DateTime(2026, 12, 19, 23, 0, 0, DateTimeKind.Utc));

        Assert.Matches("^PS-20261219-[A-HJ-NP-Z2-9]{6}$", number);
    }
}
