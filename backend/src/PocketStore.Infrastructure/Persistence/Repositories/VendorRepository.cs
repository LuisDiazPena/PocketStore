using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IVendorRepository"/>.</summary>
internal sealed class VendorRepository(PocketStoreDbContext db) : IVendorRepository
{
    /// <inheritdoc />
    public Task<Vendor?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        db.Vendors.FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<Vendor?> GetByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        db.Vendors.AsNoTracking().FirstOrDefaultAsync(v => v.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<Guid, string>> GetNamesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        await db.Vendors.Where(v => ids.Contains(v.Id)).ToDictionaryAsync(v => v.Id, v => v.StoreName, cancellationToken);

    /// <inheritdoc />
    public async Task<PagedResult<AdminVendorDto>> ListAsync(VendorStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        var filtered = db.Vendors.AsNoTracking().Where(v => status == null || v.Status == status);
        var total = await filtered.CountAsync(cancellationToken);
        var items = await ToAdminView(filtered.OrderBy(v => v.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize))
            .ToListAsync(cancellationToken);
        return new PagedResult<AdminVendorDto>(items, page, pageSize, total);
    }

    /// <inheritdoc />
    public Task<AdminVendorDto?> GetAdminViewAsync(Guid id, CancellationToken cancellationToken) =>
        ToAdminView(db.Vendors.AsNoTracking().Where(v => v.Id == id)).FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken) =>
        db.Vendors.AnyAsync(v => v.Slug == slug, cancellationToken);

    /// <inheritdoc />
    public void Add(Vendor vendor) => db.Vendors.Add(vendor);

    private IQueryable<AdminVendorDto> ToAdminView(IQueryable<Vendor> vendors) =>
        from v in vendors
        join u in db.Users on v.UserId equals u.Id
        orderby v.CreatedAt
        select new AdminVendorDto(v.Id, v.UserId, u.Email ?? string.Empty, v.StoreName, v.Slug, v.Description, v.Status, v.CreatedAt, v.ApprovedAt);
}
