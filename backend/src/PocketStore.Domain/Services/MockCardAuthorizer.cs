namespace PocketStore.Domain.Services;

/// <summary>Result of a mock card authorization.</summary>
public enum CardAuthorizationOutcome
{
    /// <summary>Card accepted.</summary>
    Approved = 0,

    /// <summary>Valid card refused by the simulated issuer.</summary>
    Declined = 1,

    /// <summary>Malformed number or failed Luhn check.</summary>
    Invalid = 2,
}

/// <summary>Mock authorization result. Only the last 4 digits and brand are kept; never the full number.</summary>
/// <param name="Outcome">Authorization outcome.</param>
/// <param name="Last4">Last 4 digits when the number is well formed.</param>
/// <param name="Brand">Detected brand when the number is well formed.</param>
public sealed record CardAuthorization(CardAuthorizationOutcome Outcome, string? Last4, string? Brand);

/// <summary>Simulated card issuer: Luhn-valid numbers are approved except those ending in <see cref="DeclinedSuffix"/>.</summary>
public static class MockCardAuthorizer
{
    /// <summary>Card numbers ending with this suffix are always declined.</summary>
    public const string DeclinedSuffix = "0002";

    /// <summary>Authorizes a card number.</summary>
    /// <param name="cardNumber">Card number; spaces and hyphens are ignored.</param>
    /// <returns>The authorization result.</returns>
    public static CardAuthorization Authorize(string? cardNumber)
    {
        var digits = new string((cardNumber ?? string.Empty).Where(c => c is not (' ' or '-')).ToArray());
        if (digits.Length is < 12 or > 19 || !digits.All(char.IsAsciiDigit) || !PassesLuhn(digits))
        {
            return new CardAuthorization(CardAuthorizationOutcome.Invalid, null, null);
        }

        var outcome = digits.EndsWith(DeclinedSuffix, StringComparison.Ordinal)
            ? CardAuthorizationOutcome.Declined
            : CardAuthorizationOutcome.Approved;
        return new CardAuthorization(outcome, digits[^4..], DetectBrand(digits));
    }

    internal static bool PassesLuhn(string digits)
    {
        var sum = 0;
        for (var i = 0; i < digits.Length; i++)
        {
            var digit = digits[digits.Length - 1 - i] - '0';
            if (i % 2 == 1)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
        }

        return sum % 10 == 0;
    }

    private static string DetectBrand(string digits)
    {
        var prefix2 = int.Parse(digits[..2], System.Globalization.CultureInfo.InvariantCulture);
        var prefix4 = int.Parse(digits[..4], System.Globalization.CultureInfo.InvariantCulture);
        return digits[0] switch
        {
            '4' => "Visa",
            _ when prefix2 is >= 51 and <= 55 || prefix4 is >= 2221 and <= 2720 => "Mastercard",
            _ when prefix2 is 34 or 37 => "Amex",
            _ => "Card",
        };
    }
}
