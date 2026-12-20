using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Services;

/// <summary>Profile and address book of the signed-in user. Every query is scoped to the caller.</summary>
public sealed class AccountService(IIdentityService identity, IAddressRepository addresses, IUnitOfWork unitOfWork)
{
    /// <summary>Gets the caller's profile.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The profile.</returns>
    /// <exception cref="NotFoundException">The user no longer exists.</exception>
    public async Task<ProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        var account = await identity.FindByIdAsync(userId, cancellationToken) ?? throw new NotFoundException("User");
        return new ProfileDto(account.Id, account.Email, account.FirstName, account.LastName);
    }

    /// <summary>Updates the caller's names.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="request">New names (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated profile.</returns>
    public async Task<ProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await identity.UpdateNamesAsync(userId, request.FirstName.Trim(), request.LastName.Trim(), cancellationToken);
        return await GetProfileAsync(userId, cancellationToken);
    }

    /// <summary>Lists the caller's addresses, default first.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The addresses.</returns>
    public async Task<IReadOnlyList<AddressDto>> ListAddressesAsync(Guid userId, CancellationToken cancellationToken) =>
        (await addresses.ListByUserAsync(userId, cancellationToken)).Select(a => a.ToDto()).ToList();

    /// <summary>Adds an address. The first address always becomes the default.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="request">Address fields (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The new address.</returns>
    public Task<AddressDto> CreateAddressAsync(Guid userId, AddressRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var details = request.ToShippingAddress();
        return unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var existing = await addresses.ListByUserAsync(userId, ct);
                var makeDefault = request.IsDefault || existing.Count == 0;
                if (makeDefault)
                {
                    await ClearDefaultAsync(existing, ct);
                }

                var address = Address.Create(userId, details, makeDefault);
                addresses.Add(address);
                await unitOfWork.SaveChangesAsync(ct);
                return address.ToDto();
            },
            cancellationToken);
    }

    /// <summary>Updates one of the caller's addresses. The default can be moved, not removed.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="addressId">Address id.</param>
    /// <param name="request">Address fields (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated address.</returns>
    /// <exception cref="NotFoundException">The address does not belong to the caller.</exception>
    public Task<AddressDto> UpdateAddressAsync(Guid userId, Guid addressId, AddressRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var details = request.ToShippingAddress();
        return unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var all = await addresses.ListByUserAsync(userId, ct);
                var address = all.FirstOrDefault(a => a.Id == addressId) ?? throw new NotFoundException("Address");
                address.Update(details);
                if (request.IsDefault && !address.IsDefault)
                {
                    await ClearDefaultAsync(all, ct);
                    address.MarkAsDefault();
                }

                await unitOfWork.SaveChangesAsync(ct);
                return address.ToDto();
            },
            cancellationToken);
    }

    /// <summary>Makes one of the caller's addresses the default.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="addressId">Address id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The address.</returns>
    /// <exception cref="NotFoundException">The address does not belong to the caller.</exception>
    public Task<AddressDto> SetDefaultAddressAsync(Guid userId, Guid addressId, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var all = await addresses.ListByUserAsync(userId, ct);
                var address = all.FirstOrDefault(a => a.Id == addressId) ?? throw new NotFoundException("Address");
                if (!address.IsDefault)
                {
                    await ClearDefaultAsync(all, ct);
                    address.MarkAsDefault();
                    await unitOfWork.SaveChangesAsync(ct);
                }

                return address.ToDto();
            },
            cancellationToken);

    /// <summary>Deletes one of the caller's addresses; if it was the default, the newest remaining one takes over.</summary>
    /// <param name="userId">Caller.</param>
    /// <param name="addressId">Address id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when deleted.</returns>
    /// <exception cref="NotFoundException">The address does not belong to the caller.</exception>
    public Task DeleteAddressAsync(Guid userId, Guid addressId, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var all = await addresses.ListByUserAsync(userId, ct);
                var address = all.FirstOrDefault(a => a.Id == addressId) ?? throw new NotFoundException("Address");
                addresses.Remove(address);
                await unitOfWork.SaveChangesAsync(ct);

                var successor = address.IsDefault ? all.Where(a => a.Id != addressId).MaxBy(a => a.CreatedAt) : null;
                if (successor is not null)
                {
                    successor.MarkAsDefault();
                    await unitOfWork.SaveChangesAsync(ct);
                }

                return true;
            },
            cancellationToken);

    // Saved separately because the filtered unique index would reject two defaults within one batch.
    private async Task ClearDefaultAsync(IReadOnlyList<Address> all, CancellationToken cancellationToken)
    {
        var current = all.Where(a => a.IsDefault).ToList();
        if (current.Count == 0)
        {
            return;
        }

        current.ForEach(a => a.ClearDefault());
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
