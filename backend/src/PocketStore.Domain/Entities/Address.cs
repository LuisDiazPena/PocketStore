using PocketStore.Domain.Common;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Domain.Entities;

/// <summary>An entry of a user's address book. At most one per user is the default (enforced by the application and a filtered unique index).</summary>
public sealed class Address : Entity
{
    private Address()
    {
        FullName = Phone = Line1 = City = Province = Country = string.Empty;
    }

    /// <summary>Gets the owner user id.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Gets the recipient's full name.</summary>
    public string FullName { get; private set; }

    /// <summary>Gets the contact phone.</summary>
    public string Phone { get; private set; }

    /// <summary>Gets the first address line.</summary>
    public string Line1 { get; private set; }

    /// <summary>Gets the optional second address line.</summary>
    public string? Line2 { get; private set; }

    /// <summary>Gets the city.</summary>
    public string City { get; private set; }

    /// <summary>Gets the province.</summary>
    public string Province { get; private set; }

    /// <summary>Gets the optional postal code.</summary>
    public string? PostalCode { get; private set; }

    /// <summary>Gets the ISO 3166-1 alpha-2 country code.</summary>
    public string Country { get; private set; }

    /// <summary>Gets a value indicating whether this is the user's default address.</summary>
    public bool IsDefault { get; private set; }

    /// <summary>Creates an address for a user.</summary>
    /// <param name="userId">Owner user id.</param>
    /// <param name="details">Validated address details.</param>
    /// <param name="isDefault">Whether it becomes the default address.</param>
    /// <returns>The address.</returns>
    public static Address Create(Guid userId, ShippingAddress details, bool isDefault)
    {
        var address = new Address { UserId = Guard.NotEmpty(userId, nameof(UserId)), IsDefault = isDefault };
        address.Update(details);
        return address;
    }

    /// <summary>Replaces the address details.</summary>
    /// <param name="details">Validated address details.</param>
    public void Update(ShippingAddress details)
    {
        ArgumentNullException.ThrowIfNull(details);
        FullName = details.FullName;
        Phone = details.Phone;
        Line1 = details.Line1;
        Line2 = details.Line2;
        City = details.City;
        Province = details.Province;
        PostalCode = details.PostalCode;
        Country = details.Country;
    }

    /// <summary>Makes this the default address; the caller must clear the previous default.</summary>
    public void MarkAsDefault() => IsDefault = true;

    /// <summary>Removes the default flag.</summary>
    public void ClearDefault() => IsDefault = false;

    /// <summary>Copies the address into an order snapshot.</summary>
    /// <returns>The snapshot.</returns>
    public ShippingAddress ToShippingAddress() =>
        ShippingAddress.Create(FullName, Phone, Line1, Line2, City, Province, PostalCode, Country);
}
