using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;

namespace PocketStore.Application.Services;

/// <summary>Store settings: public read and admin update.</summary>
public sealed class StoreSettingsService(IStoreSettingsRepository settings, IUnitOfWork unitOfWork)
{
    /// <summary>Gets the current settings.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The settings.</returns>
    public async Task<StoreSettingsDto> GetAsync(CancellationToken cancellationToken) =>
        (await settings.GetAsync(cancellationToken)).ToDto();

    /// <summary>Updates the settings; existing orders keep their snapshots.</summary>
    /// <param name="request">New values (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The settings.</returns>
    /// <exception cref="Common.Exceptions.ConflictException">Another admin saved first.</exception>
    public async Task<StoreSettingsDto> UpdateAsync(StoreSettingsDto request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var current = await settings.GetAsync(cancellationToken);
        current.Update(request.TaxRate, request.ShippingFeePerVendor, request.FreeShippingThreshold, request.UsdToDopRate);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return current.ToDto();
    }
}
