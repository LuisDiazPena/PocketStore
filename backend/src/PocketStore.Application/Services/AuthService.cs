using PocketStore.Application.Common;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.DTOs;
using PocketStore.Application.Interfaces;
using PocketStore.Application.Interfaces.Repositories;
using PocketStore.Application.Security;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Services;

/// <summary>Registration, login and refresh-token rotation (§6).</summary>
public sealed class AuthService(
    IIdentityService identity,
    IVendorRepository vendors,
    IRefreshTokenRepository refreshTokens,
    IJwtService jwt,
    IImageStorageService images,
    IUnitOfWork unitOfWork,
    IClock clock)
{
    private const string InvalidSession = "The session is invalid or expired.";

    /// <summary>Registers a customer and signs them in.</summary>
    /// <param name="request">Registration data (validated).</param>
    /// <param name="ipAddress">Caller IP for the refresh token record.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Tokens and the user.</returns>
    /// <exception cref="ConflictException">The email is already registered.</exception>
    public Task<AuthResult> RegisterAsync(RegisterRequest request, string? ipAddress, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var userId = await identity.CreateUserAsync(
                    request.Email.Trim(), request.Password, request.FirstName.Trim(), request.LastName.Trim(), RoleNames.Customer, ct);
                return await IssueAsync(userId, null, ipAddress, null, ct);
            },
            cancellationToken);
    }

    /// <summary>Creates a vendor account with a pending store and signs the user in.</summary>
    /// <param name="request">Application data (validated).</param>
    /// <param name="ipAddress">Caller IP for the refresh token record.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Tokens and the user; the vendor status is Pending until an admin approves it.</returns>
    /// <exception cref="ConflictException">The email is already registered.</exception>
    /// <exception cref="RequestValidationException">The logo URL is not allowed.</exception>
    public Task<AuthResult> RegisterVendorAsync(RegisterVendorRequest request, string? ipAddress, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!string.IsNullOrWhiteSpace(request.LogoUrl) && !images.IsAllowed(request.LogoUrl))
        {
            throw new RequestValidationException(nameof(request.LogoUrl), "The logo URL must be https on an allowed image host.");
        }

        return unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var userId = await identity.CreateUserAsync(
                    request.Email.Trim(), request.Password, request.FirstName.Trim(), request.LastName.Trim(), RoleNames.Vendor, ct);
                var slug = await UniqueSlug.AllocateAsync(request.StoreName, vendors.SlugExistsAsync, ct);
                vendors.Add(Vendor.Apply(userId, request.StoreName, request.StoreDescription, request.LogoUrl, slug));
                await unitOfWork.SaveChangesAsync(ct);
                return await IssueAsync(userId, null, ipAddress, null, ct);
            },
            cancellationToken);
    }

    /// <summary>Signs a user in. Failed attempts count towards the lockout.</summary>
    /// <param name="request">Credentials.</param>
    /// <param name="ipAddress">Caller IP.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Tokens and the user.</returns>
    /// <exception cref="UnauthorizedException">Invalid credentials or a locked account.</exception>
    public async Task<AuthResult> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var check = await identity.CheckCredentialsAsync(request.Email.Trim(), request.Password, cancellationToken);
        return check switch
        {
            { Outcome: CredentialOutcome.Success, UserId: { } userId } => await IssueAsync(userId, null, ipAddress, null, cancellationToken),
            { Outcome: CredentialOutcome.LockedOut } =>
                throw new UnauthorizedException("Too many failed attempts. The account is locked for 15 minutes."),
            _ => throw new UnauthorizedException("Invalid email or password."),
        };
    }

    /// <summary>
    /// Rotates a refresh token. Presenting a token that was already rotated or revoked revokes its whole family,
    /// because it means the token leaked.
    /// </summary>
    /// <param name="rawToken">Token from the cookie.</param>
    /// <param name="ipAddress">Caller IP.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>New tokens and the user.</returns>
    /// <exception cref="UnauthorizedException">The token is unknown, expired, revoked or reused.</exception>
    public async Task<AuthResult> RefreshAsync(string? rawToken, string? ipAddress, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(rawToken))
        {
            throw new UnauthorizedException(InvalidSession);
        }

        var hash = RefreshTokenCrypto.Hash(rawToken);

        // The family revocation must commit even though the caller gets a 401, so failure is a result, not an exception.
        var result = await unitOfWork.ExecuteInTransactionAsync<AuthResult?>(
            async ct =>
            {
                var now = clock.UtcNow;
                var current = await refreshTokens.FindByHashAsync(hash, ct);
                if (current is null || current.ExpiresAt <= now)
                {
                    return null;
                }

                var nextRaw = RefreshTokenCrypto.Generate();
                if (current.RevokedAt is not null
                    || !await refreshTokens.TryRevokeAsync(current.Id, now, RefreshTokenCrypto.Hash(nextRaw), ct))
                {
                    await refreshTokens.RevokeFamilyAsync(current.FamilyId, now, ct);
                    return null;
                }

                return await IssueAsync(current.UserId, current.FamilyId, ipAddress, nextRaw, ct);
            },
            cancellationToken);

        return result ?? throw new UnauthorizedException(InvalidSession);
    }

    /// <summary>Revokes the token's whole family. Unknown tokens are ignored so logout always succeeds.</summary>
    /// <param name="rawToken">Token from the cookie, if any.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when revoked.</returns>
    public async Task LogoutAsync(string? rawToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(rawToken))
        {
            return;
        }

        var token = await refreshTokens.FindByHashAsync(RefreshTokenCrypto.Hash(rawToken), cancellationToken);
        if (token is not null)
        {
            await refreshTokens.RevokeFamilyAsync(token.FamilyId, clock.UtcNow, cancellationToken);
        }
    }

    /// <summary>Gets the signed-in user.</summary>
    /// <param name="userId">User id from the token.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The user.</returns>
    /// <exception cref="UnauthorizedException">The user no longer exists.</exception>
    public async Task<CurrentUserDto> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var account = await identity.FindByIdAsync(userId, cancellationToken) ?? throw new UnauthorizedException(InvalidSession);
        var vendor = await vendors.GetByUserAsync(userId, cancellationToken);
        return ToCurrentUser(account, vendor);
    }

    private async Task<AuthResult> IssueAsync(Guid userId, Guid? familyId, string? ipAddress, string? rawToken, CancellationToken cancellationToken)
    {
        var account = await identity.FindByIdAsync(userId, cancellationToken) ?? throw new UnauthorizedException(InvalidSession);
        var vendor = await vendors.GetByUserAsync(userId, cancellationToken);
        var user = ToCurrentUser(account, vendor);
        var access = jwt.CreateAccessToken(new TokenSubject(user.Id, user.Email, user.Roles, user.VendorId, user.VendorStatus));

        rawToken ??= RefreshTokenCrypto.Generate();
        var expiresAt = clock.UtcNow.Add(jwt.RefreshTokenLifetime);
        refreshTokens.Add(RefreshToken.Issue(
            userId, RefreshTokenCrypto.Hash(rawToken), familyId ?? Guid.CreateVersion7(), expiresAt, ipAddress));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new AuthResult(access.Token, access.ExpiresAt, rawToken, expiresAt, user);
    }

    private static CurrentUserDto ToCurrentUser(UserAccount account, Vendor? vendor) => new(
        account.Id,
        account.Email,
        account.FirstName,
        account.LastName,
        account.Roles,
        vendor?.Id,
        vendor?.Status.ToString());
}
