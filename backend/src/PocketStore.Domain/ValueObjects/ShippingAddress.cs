using PocketStore.Domain.Common;

namespace PocketStore.Domain.ValueObjects;

/// <summary>Immutable copy of a delivery address stored on an order, so later address edits never rewrite history.</summary>
public sealed record ShippingAddress
{
    /// <summary>Maximum length of name, phone, city and province.</summary>
    public const int ShortMaxLength = 100;

    /// <summary>Maximum length of address lines.</summary>
    public const int LineMaxLength = 200;

    /// <summary>Maximum length of the postal code.</summary>
    public const int PostalCodeMaxLength = 20;

    /// <summary>Default ISO 3166-1 alpha-2 country code.</summary>
    public const string DefaultCountry = "DO";

    private ShippingAddress()
    {
        FullName = Phone = Line1 = City = Province = Country = string.Empty;
    }

    /// <summary>Gets the recipient's full name.</summary>
    public string FullName { get; private init; }

    /// <summary>Gets the contact phone.</summary>
    public string Phone { get; private init; }

    /// <summary>Gets the first address line.</summary>
    public string Line1 { get; private init; }

    /// <summary>Gets the optional second address line.</summary>
    public string? Line2 { get; private init; }

    /// <summary>Gets the city.</summary>
    public string City { get; private init; }

    /// <summary>Gets the province.</summary>
    public string Province { get; private init; }

    /// <summary>Gets the optional postal code.</summary>
    public string? PostalCode { get; private init; }

    /// <summary>Gets the ISO 3166-1 alpha-2 country code.</summary>
    public string Country { get; private init; }

    /// <summary>Creates a validated shipping address.</summary>
    /// <param name="fullName">Recipient's full name.</param>
    /// <param name="phone">Contact phone.</param>
    /// <param name="line1">First address line.</param>
    /// <param name="line2">Optional second address line.</param>
    /// <param name="city">City.</param>
    /// <param name="province">Province.</param>
    /// <param name="postalCode">Optional postal code.</param>
    /// <param name="country">ISO 3166-1 alpha-2 country code; defaults to <see cref="DefaultCountry"/>.</param>
    /// <returns>The address.</returns>
    /// <exception cref="Exceptions.DomainValidationException">A value is missing or too long.</exception>
    public static ShippingAddress Create(
        string fullName,
        string phone,
        string line1,
        string? line2,
        string city,
        string province,
        string? postalCode,
        string? country = DefaultCountry)
    {
        return new ShippingAddress
        {
            FullName = Guard.Required(fullName, nameof(FullName), ShortMaxLength),
            Phone = Guard.Required(phone, nameof(Phone), ShortMaxLength),
            Line1 = Guard.Required(line1, nameof(Line1), LineMaxLength),
            Line2 = Guard.Optional(line2, nameof(Line2), LineMaxLength),
            City = Guard.Required(city, nameof(City), ShortMaxLength),
            Province = Guard.Required(province, nameof(Province), ShortMaxLength),
            PostalCode = Guard.Optional(postalCode, nameof(PostalCode), PostalCodeMaxLength),
            Country = NormalizeCountry(country),
        };
    }

    private static string NormalizeCountry(string? country)
    {
        var value = Guard.Optional(country, nameof(Country), 2)?.ToUpperInvariant() ?? DefaultCountry;
        return value.Length == 2 && value.All(char.IsAsciiLetterUpper)
            ? value
            : throw new Exceptions.DomainValidationException("Country must be a 2-letter ISO code.");
    }
}
