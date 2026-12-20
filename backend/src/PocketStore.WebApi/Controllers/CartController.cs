using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>The customer's server-side cart.</summary>
/// <param name="cart">Cart service.</param>
[ApiController]
[Authorize(Policy = Policies.Customer)]
[Route("api/cart")]
public sealed class CartController(CartService cart) : ControllerBase
{
    /// <summary>Gets the cart.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cart.</returns>
    [HttpGet]
    public Task<CartDto> Get(CancellationToken cancellationToken) =>
        cart.GetAsync(User.GetUserId(), cancellationToken);

    /// <summary>Adds a variant (quantities add up).</summary>
    /// <param name="request">Variant and quantity.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cart.</returns>
    [HttpPost("items")]
    public Task<CartDto> AddItem(AddCartItemRequest request, CancellationToken cancellationToken) =>
        cart.AddItemAsync(User.GetUserId(), request, cancellationToken);

    /// <summary>Sets a line quantity.</summary>
    /// <param name="variantId">Variant id.</param>
    /// <param name="request">New quantity.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cart.</returns>
    [HttpPut("items/{variantId:guid}")]
    public Task<CartDto> UpdateItem(Guid variantId, UpdateCartItemRequest request, CancellationToken cancellationToken) =>
        cart.UpdateItemAsync(User.GetUserId(), variantId, request, cancellationToken);

    /// <summary>Removes a line.</summary>
    /// <param name="variantId">Variant id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cart.</returns>
    [HttpDelete("items/{variantId:guid}")]
    public Task<CartDto> RemoveItem(Guid variantId, CancellationToken cancellationToken) =>
        cart.RemoveItemAsync(User.GetUserId(), variantId, cancellationToken);

    /// <summary>Merges the guest cart after login, capping quantities at stock.</summary>
    /// <param name="request">Guest cart lines.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The merged cart.</returns>
    [HttpPost("merge")]
    public Task<CartDto> Merge(MergeCartRequest request, CancellationToken cancellationToken) =>
        cart.MergeAsync(User.GetUserId(), request, cancellationToken);
}
