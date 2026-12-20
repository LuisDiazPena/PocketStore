using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PocketStore.Application.DTOs;
using PocketStore.Application.Services;
using PocketStore.WebApi.Contracts;
using PocketStore.WebApi.Hosting;
using PocketStore.WebApi.Security;

namespace PocketStore.WebApi.Controllers;

/// <summary>Registration, login, refresh-token rotation and logout (§6).</summary>
/// <param name="auth">Auth service.</param>
[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(AuthService auth) : ControllerBase
{
    /// <summary>Registers a customer and signs them in.</summary>
    /// <param name="request">Registration data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The access token and user; the refresh token is set as a cookie.</returns>
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitSettings.AuthPolicy)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken) =>
        SignIn(await auth.RegisterAsync(request, ClientIp(), cancellationToken));

    /// <summary>Creates a vendor account with a store pending approval.</summary>
    /// <param name="request">Vendor application.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The access token and user; the refresh token is set as a cookie.</returns>
    [HttpPost("register-vendor")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitSettings.AuthPolicy)]
    public async Task<ActionResult<AuthResponse>> RegisterVendor(RegisterVendorRequest request, CancellationToken cancellationToken) =>
        SignIn(await auth.RegisterVendorAsync(request, ClientIp(), cancellationToken));

    /// <summary>Signs a user in.</summary>
    /// <param name="request">Credentials.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The access token and user; the refresh token is set as a cookie.</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitSettings.AuthPolicy)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken) =>
        SignIn(await auth.LoginAsync(request, ClientIp(), cancellationToken));

    /// <summary>Rotates the refresh token from the <c>ps_rt</c> cookie. Requires <c>X-Requested-With: PocketStore</c>.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A new access token; the rotated refresh token is set as a cookie.</returns>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitSettings.AuthPolicy)]
    public async Task<ActionResult<AuthResponse>> Refresh(CancellationToken cancellationToken)
    {
        if (Request.Headers[RefreshCookie.CsrfHeader] != RefreshCookie.CsrfHeaderValue)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Bad request",
                detail: $"The {RefreshCookie.CsrfHeader} header is required.");
        }

        try
        {
            return SignIn(await auth.RefreshAsync(RefreshCookie.Read(Request), ClientIp(), cancellationToken));
        }
        catch (Application.Common.Exceptions.UnauthorizedException)
        {
            // A dead token must not linger in the browser and trigger refresh loops.
            RefreshCookie.Delete(Response);
            throw;
        }
    }

    /// <summary>Revokes the session's refresh token family and clears the cookie.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpPost("logout")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitSettings.AuthPolicy)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await auth.LogoutAsync(RefreshCookie.Read(Request), cancellationToken);
        RefreshCookie.Delete(Response);
        return NoContent();
    }

    /// <summary>Gets the signed-in user.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The user.</returns>
    [HttpGet("me")]
    public Task<CurrentUserDto> Me(CancellationToken cancellationToken) =>
        auth.GetCurrentUserAsync(User.GetUserId(), cancellationToken);

    private AuthResponse SignIn(AuthResult result)
    {
        RefreshCookie.Append(Response, result.RefreshToken, result.RefreshTokenExpiresAt);
        return new AuthResponse(result.AccessToken, result.AccessTokenExpiresAt, result.User);
    }

    private string? ClientIp() => HttpContext.Connection.RemoteIpAddress?.ToString();
}
