using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>The signed-in user's profile and address book.</summary>
/// <param name="account">Account service.</param>
[ApiController]
[Route("api/account")]
public sealed class AccountController(AccountService account) : ControllerBase
{
    /// <summary>Gets the profile.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The profile.</returns>
    [HttpGet("profile")]
    public Task<ProfileDto> GetProfile(CancellationToken cancellationToken) =>
        account.GetProfileAsync(User.GetUserId(), cancellationToken);

    /// <summary>Updates the profile.</summary>
    /// <param name="request">New names.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The profile.</returns>
    [HttpPut("profile")]
    public Task<ProfileDto> UpdateProfile(UpdateProfileRequest request, CancellationToken cancellationToken) =>
        account.UpdateProfileAsync(User.GetUserId(), request, cancellationToken);

    /// <summary>Lists the addresses.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The addresses, default first.</returns>
    [HttpGet("addresses")]
    public Task<IReadOnlyList<AddressDto>> ListAddresses(CancellationToken cancellationToken) =>
        account.ListAddressesAsync(User.GetUserId(), cancellationToken);

    /// <summary>Adds an address.</summary>
    /// <param name="request">Address data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The new address (201).</returns>
    [HttpPost("addresses")]
    public async Task<ActionResult<AddressDto>> CreateAddress(AddressRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await account.CreateAddressAsync(User.GetUserId(), request, cancellationToken));

    /// <summary>Updates an address.</summary>
    /// <param name="id">Address id.</param>
    /// <param name="request">Address data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The address.</returns>
    [HttpPut("addresses/{id:guid}")]
    public Task<AddressDto> UpdateAddress(Guid id, AddressRequest request, CancellationToken cancellationToken) =>
        account.UpdateAddressAsync(User.GetUserId(), id, request, cancellationToken);

    /// <summary>Makes an address the default.</summary>
    /// <param name="id">Address id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The address.</returns>
    [HttpPut("addresses/{id:guid}/default")]
    public Task<AddressDto> SetDefaultAddress(Guid id, CancellationToken cancellationToken) =>
        account.SetDefaultAddressAsync(User.GetUserId(), id, cancellationToken);

    /// <summary>Deletes an address.</summary>
    /// <param name="id">Address id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("addresses/{id:guid}")]
    public async Task<IActionResult> DeleteAddress(Guid id, CancellationToken cancellationToken)
    {
        await account.DeleteAddressAsync(User.GetUserId(), id, cancellationToken);
        return NoContent();
    }
}
