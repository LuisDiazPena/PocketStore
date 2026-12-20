using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Coupon persistence and atomic redemption.</summary>
public interface ICouponRepository
{
    /// <summary>Gets a coupon by normalized code.</summary>
    /// <param name="code">Upper-cased code.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked coupon, or <see langword="null"/>.</returns>
    Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken);

    /// <summary>Gets a coupon by id.</summary>
    /// <param name="id">Coupon id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked coupon, or <see langword="null"/>.</returns>
    Task<Coupon?> GetAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Lists coupons, newest first.</summary>
    /// <param name="page">1-based page.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of coupons.</returns>
    Task<PagedResult<CouponDto>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Checks whether a coupon was ever redeemed.</summary>
    /// <param name="id">Coupon id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="true"/> if redeemed.</returns>
    Task<bool> HasRedemptionsAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Atomically counts one use if the coupon is still active, in its window and under its limit.</summary>
    /// <param name="couponId">Coupon id.</param>
    /// <param name="utcNow">Current time.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see langword="false"/> if no row qualified.</returns>
    Task<bool> TryRedeemAsync(Guid couponId, DateTime utcNow, CancellationToken cancellationToken);

    /// <summary>Tracks a new coupon.</summary>
    /// <param name="coupon">The coupon.</param>
    void Add(Coupon coupon);

    /// <summary>Marks a never-redeemed coupon for deletion.</summary>
    /// <param name="coupon">The coupon.</param>
    void Remove(Coupon coupon);

    /// <summary>Tracks a redemption record.</summary>
    /// <param name="redemption">The redemption.</param>
    void AddRedemption(CouponRedemption redemption);
}
