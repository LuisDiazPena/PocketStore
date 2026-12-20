using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Vendor persistence.</summary>
public interface IVendorRepository
{
    /// <summary>Gets a vendor by id.</summary>
    /// <param name="id">Vendor id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked vendor, or <see langword="null"/>.</returns>
    Task<Vendor?> GetAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Gets the vendor owned by a user.</summary>
    /// <param name="userId">User id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor, or <see langword="null"/>.</returns>
    Task<Vendor?> GetByUserAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Gets store names by vendor id.</summary>
    /// <param name="ids">Vendor ids.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Names keyed by id.</returns>
    Task<IReadOnlyDictionary<Guid, string>> GetNamesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    /// <summary>Lists vendors for the admin, oldest application first.</summary>
    /// <param name="status">Optional status filter.</param>
    /// <param name="page">1-based page.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of vendors.</returns>
    Task<PagedResult<AdminVendorDto>> ListAsync(VendorStatus? status, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets one vendor as the admin sees it.</summary>
    /// <param name="id">Vendor id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor, or <see langword="null"/>.</returns>
    Task<AdminVendorDto?> GetAdminViewAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Checks whether a store slug is taken.</summary>
    /// <param name="slug">Slug.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="true"/> if taken.</returns>
    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken);

    /// <summary>Tracks a new vendor.</summary>
    /// <param name="vendor">The vendor.</param>
    void Add(Vendor vendor);
}
