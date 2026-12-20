using PocketStore.Application.Common;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Mapping;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Services;

/// <summary>Admin coupon CRUD.</summary>
public sealed class CouponService(ICouponRepository coupons, IUnitOfWork unitOfWork)
{
    /// <summary>Lists coupons.</summary>
    /// <param name="request">Paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of coupons.</returns>
    public Task<PagedResult<CouponDto>> ListAsync(PageRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var (page, pageSize) = Paging.Normalize(request.Page, request.PageSize);
        return coupons.ListAsync(page, pageSize, cancellationToken);
    }

    /// <summary>Gets a coupon.</summary>
    /// <param name="id">Coupon id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The coupon.</returns>
    /// <exception cref="NotFoundException">Unknown coupon.</exception>
    public async Task<CouponDto> GetAsync(Guid id, CancellationToken cancellationToken) =>
        (await coupons.GetAsync(id, cancellationToken) ?? throw new NotFoundException("Coupon")).ToDto();

    /// <summary>Creates a coupon.</summary>
    /// <param name="request">Coupon data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The coupon.</returns>
    /// <exception cref="ConflictException">The code is taken.</exception>
    public async Task<CouponDto> CreateAsync(CouponRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var coupon = Coupon.Create(
            request.Code, request.Type, request.Value, request.MinOrderAmount, request.StartsAt, request.ExpiresAt, request.UsageLimit);
        SetActive(coupon, request.IsActive);
        coupons.Add(coupon);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return coupon.ToDto();
    }

    /// <summary>Updates a coupon. The code cannot change because orders keep it as a snapshot.</summary>
    /// <param name="id">Coupon id.</param>
    /// <param name="request">Coupon data (validated).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The coupon.</returns>
    /// <exception cref="NotFoundException">Unknown coupon.</exception>
    /// <exception cref="RequestValidationException">The code differs.</exception>
    public async Task<CouponDto> UpdateAsync(Guid id, CouponRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var coupon = await coupons.GetAsync(id, cancellationToken) ?? throw new NotFoundException("Coupon");
        if (Coupon.NormalizeCode(request.Code) != coupon.Code)
        {
            throw new RequestValidationException(nameof(request.Code), "A coupon code cannot be changed.");
        }

        coupon.Update(request.Type, request.Value, request.MinOrderAmount, request.StartsAt, request.ExpiresAt, request.UsageLimit);
        SetActive(coupon, request.IsActive);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return coupon.ToDto();
    }

    /// <summary>Deletes a coupon that was never redeemed.</summary>
    /// <param name="id">Coupon id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when deleted.</returns>
    /// <exception cref="NotFoundException">Unknown coupon.</exception>
    /// <exception cref="ConflictException">It was redeemed; deactivate it instead.</exception>
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var coupon = await coupons.GetAsync(id, cancellationToken) ?? throw new NotFoundException("Coupon");
        if (await coupons.HasRedemptionsAsync(id, cancellationToken))
        {
            throw new ConflictException("A redeemed coupon cannot be deleted; deactivate it instead.");
        }

        coupons.Remove(coupon);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void SetActive(Coupon coupon, bool isActive)
    {
        if (isActive)
        {
            coupon.Activate();
        }
        else
        {
            coupon.Deactivate();
        }
    }
}
