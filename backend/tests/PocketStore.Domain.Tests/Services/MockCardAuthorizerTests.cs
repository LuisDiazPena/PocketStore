using PocketStore.Domain.Services;

namespace PocketStore.Domain.Tests.Services;

public class MockCardAuthorizerTests
{
    [Theory]
    [InlineData("4242 4242 4242 4242", "4242", "Visa")]
    [InlineData("5555-5555-5555-4444", "4444", "Mastercard")]
    [InlineData("378282246310005", "0005", "Amex")]
    public void Luhn_valid_cards_are_approved(string number, string last4, string brand)
    {
        var result = MockCardAuthorizer.Authorize(number);

        Assert.Equal(CardAuthorizationOutcome.Approved, result.Outcome);
        Assert.Equal(last4, result.Last4);
        Assert.Equal(brand, result.Brand);
    }

    [Fact]
    public void Card_ending_in_0002_is_declined()
    {
        Assert.Equal(CardAuthorizationOutcome.Declined, MockCardAuthorizer.Authorize("4000000000000002").Outcome);
    }

    [Theory]
    [InlineData("4242424242424241")]
    [InlineData("4242abcd42424242")]
    [InlineData("4242")]
    [InlineData(null)]
    public void Malformed_or_luhn_invalid_cards_are_invalid(string? number)
    {
        var result = MockCardAuthorizer.Authorize(number);

        Assert.Equal(CardAuthorizationOutcome.Invalid, result.Outcome);
        Assert.Null(result.Last4);
    }
}
