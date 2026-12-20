using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Domain.Entities;

namespace PocketStore.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="ICouponRepository"/>.</summary>
internal sealed class CouponRepository(PocketStoreDbContext db) : ICouponRepository
{
    /// <inheritdoc />
    public Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken) =>
        db.Coupons.FirstOrDefaultAsync(c => c.Code == code, cancellationToken);

    /// <inheritdoc />
    public Task<Coupon?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        db.Coupons.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<PagedResult<CouponDto>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var total = await db.Coupons.CountAsync(cancellationToken);
        var items = await db.Coupons
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CouponDto(c.Id, c.Code, c.Type, c.Value, c.MinOrderAmount, c.StartsAt, c.ExpiresAt, c.UsageLimit, c.UsedCount, c.IsActive))
            .ToListAsync(cancellationToken);
        return new PagedResult<CouponDto>(items, page, pageSize, total);
    }

    /// <inheritdoc />
    public Task<bool> HasRedemptionsAsync(Guid id, CancellationToken cancellationToken) =>
        db.CouponRedemptions.AnyAsync(r => r.CouponId == id, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> TryRedeemAsync(Guid couponId, DateTime utcNow, CancellationToken cancellationToken) =>
        await db.Coupons
            .Where(c => c.Id == couponId
                        && c.IsActive
                        && c.StartsAt <= utcNow
                        && c.ExpiresAt > utcNow
                        && (c.UsageLimit == null || c.UsedCount < c.UsageLimit))
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsedCount, c => c.UsedCount + 1), cancellationToken) == 1;

    /// <inheritdoc />
    public void Add(Coupon coupon) => db.Coupons.Add(coupon);

    /// <inheritdoc />
    public void Remove(Coupon coupon) => db.Coupons.Remove(coupon);

    /// <inheritdoc />
    public void AddRedemption(CouponRedemption redemption) => db.CouponRedemptions.Add(redemption);
}
