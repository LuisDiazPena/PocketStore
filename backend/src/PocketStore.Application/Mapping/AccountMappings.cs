using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;
using PocketStore.Domain.ValueObjects;

namespace PocketStore.Application.Mapping;

/// <summary>Manual mappings for account types.</summary>
public static class AccountMappings
{
    /// <summary>Maps an address to its DTO.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The DTO.</returns>
    public static AddressDto ToDto(this Address address) => new(
        address.Id,
        address.FullName,
        address.Phone,
        address.Line1,
        address.Line2,
        address.City,
        address.Province,
        address.PostalCode,
        address.Country,
        address.IsDefault);

    /// <summary>Builds a validated value object from request fields.</summary>
    /// <param name="request">The request.</param>
    /// <returns>The shipping address.</returns>
    public static ShippingAddress ToShippingAddress(this AddressRequest request) => ShippingAddress.Create(
        request.FullName,
        request.Phone,
        request.Line1,
        request.Line2,
        request.City,
        request.Province,
        request.PostalCode,
        request.Country);

    /// <summary>Maps a shipping address snapshot to its DTO.</summary>
    /// <param name="address">The snapshot.</param>
    /// <returns>The DTO.</returns>
    public static ShippingAddressDto ToDto(this ShippingAddress address) => new(
        address.FullName,
        address.Phone,
        address.Line1,
        address.Line2,
        address.City,
        address.Province,
        address.PostalCode,
        address.Country);
}
