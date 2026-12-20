using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Hosting;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Quotes and order placement (§5).</summary>
/// <param name="checkout">Checkout service.</param>
[ApiController]
[Authorize(Policy = Policies.Customer)]
[Route("api/checkout")]
public sealed class CheckoutController(CheckoutService checkout) : ControllerBase
{
    /// <summary>Prices the cart for an address, coupon and currency without changing anything.</summary>
    /// <param name="request">Quote parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The quote with a per-vendor breakdown.</returns>
    [HttpPost("quote")]
    public Task<QuoteDto> Quote(QuoteRequest request, CancellationToken cancellationToken) =>
        checkout.QuoteAsync(User.GetUserId(), request, cancellationToken);

    /// <summary>Places the order in one transaction. Repeating an <c>Idempotency-Key</c> returns the same order.</summary>
    /// <param name="idempotencyKey">Client-generated key, 8–64 characters.</param>
    /// <param name="request">Address, coupon, currency and payment.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order.</returns>
    [HttpPost("orders")]
    [EnableRateLimiting(RateLimitSettings.CheckoutPolicy)]
    public Task<OrderDetailDto> PlaceOrder(
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        PlaceOrderRequest request,
        CancellationToken cancellationToken) =>
        checkout.PlaceOrderAsync(User.GetUserId(), idempotencyKey, request, cancellationToken);
}
