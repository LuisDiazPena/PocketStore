using Microsoft.AspNetCore.Identity;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.Interfaces;

namespace PocketStore.Infrastructure.Identity;

/// <summary>ASP.NET Core Identity adapter. Lockout is applied here because the API does not use cookie sign-in.</summary>
internal sealed class IdentityService(UserManager<ApplicationUser> users) : IIdentityService
{
    /// <inheritdoc />
    public async Task<Guid> CreateUserAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        string role,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = new ApplicationUser { UserName = email, Email = email, FirstName = firstName, LastName = lastName };
        var created = await users.CreateAsync(user, password);
        if (!created.Succeeded)
        {
            if (created.Errors.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)))
            {
                throw new ConflictException("An account with this email already exists.");
            }

            throw new RequestValidationException("password", string.Join(" ", created.Errors.Select(e => e.Description)));
        }

        var roleAdded = await users.AddToRoleAsync(user, role);
        return roleAdded.Succeeded
            ? user.Id
            : throw new InvalidOperationException($"Could not assign role {role}: {string.Join(" ", roleAdded.Errors.Select(e => e.Code))}");
    }

    /// <inheritdoc />
    public async Task<CredentialCheck> CheckCredentialsAsync(string email, string password, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            return new CredentialCheck(CredentialOutcome.Invalid, null);
        }

        if (await users.IsLockedOutAsync(user))
        {
            return new CredentialCheck(CredentialOutcome.LockedOut, null);
        }

        if (await users.CheckPasswordAsync(user, password))
        {
            await users.ResetAccessFailedCountAsync(user);
            return new CredentialCheck(CredentialOutcome.Success, user.Id);
        }

        await users.AccessFailedAsync(user);
        return new CredentialCheck(await users.IsLockedOutAsync(user) ? CredentialOutcome.LockedOut : CredentialOutcome.Invalid, null);
    }

    /// <inheritdoc />
    public async Task<UserAccount?> FindByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await users.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return null;
        }

        var roles = await users.GetRolesAsync(user);
        return new UserAccount(user.Id, user.Email ?? string.Empty, user.FirstName, user.LastName, roles.Order(StringComparer.Ordinal).ToList());
    }

    /// <inheritdoc />
    public async Task UpdateNamesAsync(Guid userId, string firstName, string lastName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await users.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException("User");
        user.FirstName = firstName;
        user.LastName = lastName;
        var result = await users.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new ConflictException("The profile could not be updated. Reload it and try again.");
        }
    }
}
