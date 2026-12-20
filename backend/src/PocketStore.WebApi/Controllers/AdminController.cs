using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Store settings and marketplace metrics.</summary>
/// <param name="settings">Store settings service.</param>
/// <param name="admin">Admin service.</param>
[ApiController]
[Authorize(Policy = Policies.Admin)]
[Route("api/admin")]
public sealed class AdminController(StoreSettingsService settings, AdminService admin) : ControllerBase
{
    /// <summary>Gets the store settings.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("settings")]
    public Task<StoreSettingsDto> GetSettings(CancellationToken cancellationToken) =>
        settings.GetAsync(cancellationToken);

    /// <summary>Updates the store settings.</summary>
    /// <param name="request">New settings.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpPut("settings")]
    public Task<StoreSettingsDto> UpdateSettings(StoreSettingsDto request, CancellationToken cancellationToken) =>
        settings.UpdateAsync(request, cancellationToken);

    /// <summary>Gets GMV, orders by status, top products and pending vendors.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The metrics.</returns>
    [HttpGet("metrics")]
    public Task<AdminMetricsDto> Metrics(CancellationToken cancellationToken) =>
        admin.GetMetricsAsync(cancellationToken);
}
