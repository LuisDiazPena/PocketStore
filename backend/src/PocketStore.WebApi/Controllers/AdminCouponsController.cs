using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Coupon management.</summary>
/// <param name="coupons">Coupon service.</param>
[ApiController]
[Authorize(Policy = Policies.Admin)]
[Route("api/admin/coupons")]
public sealed class AdminCouponsController(CouponService coupons) : ControllerBase
{
    /// <summary>Lists coupons.</summary>
    /// <param name="request">Paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of coupons.</returns>
    [HttpGet]
    public Task<PagedResult<CouponDto>> List([FromQuery] PageRequest request, CancellationToken cancellationToken) =>
        coupons.ListAsync(request, cancellationToken);

    /// <summary>Gets a coupon.</summary>
    /// <param name="id">Coupon id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The coupon.</returns>
    [HttpGet("{id:guid}")]
    public Task<CouponDto> Get(Guid id, CancellationToken cancellationToken) =>
        coupons.GetAsync(id, cancellationToken);

    /// <summary>Creates a coupon.</summary>
    /// <param name="request">Coupon data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The coupon (201).</returns>
    [HttpPost]
    public async Task<ActionResult<CouponDto>> Create(CouponRequest request, CancellationToken cancellationToken)
    {
        var coupon = await coupons.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = coupon.Id }, coupon);
    }

    /// <summary>Updates a coupon (the code is immutable).</summary>
    /// <param name="id">Coupon id.</param>
    /// <param name="request">Coupon data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The coupon.</returns>
    [HttpPut("{id:guid}")]
    public Task<CouponDto> Update(Guid id, CouponRequest request, CancellationToken cancellationToken) =>
        coupons.UpdateAsync(id, request, cancellationToken);

    /// <summary>Deletes a coupon that was never redeemed.</summary>
    /// <param name="id">Coupon id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await coupons.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
