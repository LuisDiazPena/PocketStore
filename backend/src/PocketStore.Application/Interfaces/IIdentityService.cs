namespace PocketStore.Application.Interfaces;

/// <summary>A user account read from the identity store.</summary>
/// <param name="Id">User id.</param>
/// <param name="Email">Email.</param>
/// <param name="FirstName">First name.</param>
/// <param name="LastName">Last name.</param>
/// <param name="Roles">Roles.</param>
public sealed record UserAccount(Guid Id, string Email, string FirstName, string LastName, IReadOnlyList<string> Roles);

/// <summary>Outcome of a credential check.</summary>
public enum CredentialOutcome
{
    /// <summary>Email and password match.</summary>
    Success = 0,

    /// <summary>Unknown email or wrong password.</summary>
    Invalid = 1,

    /// <summary>Too many failures; the account is locked for a while.</summary>
    LockedOut = 2,
}

/// <summary>Result of a credential check.</summary>
/// <param name="Outcome">Outcome.</param>
/// <param name="UserId">User id when <see cref="CredentialOutcome.Success"/>.</param>
public sealed record CredentialCheck(CredentialOutcome Outcome, Guid? UserId);

/// <summary>User account operations backed by ASP.NET Core Identity.</summary>
public interface IIdentityService
{
    /// <summary>Creates a user with a role.</summary>
    /// <param name="email">Email.</param>
    /// <param name="password">Password.</param>
    /// <param name="firstName">First name.</param>
    /// <param name="lastName">Last name.</param>
    /// <param name="role">Role name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The new user id.</returns>
    /// <exception cref="Common.Exceptions.ConflictException">The email is already registered.</exception>
    /// <exception cref="Common.Exceptions.RequestValidationException">The password or another value is rejected.</exception>
    Task<Guid> CreateUserAsync(string email, string password, string firstName, string lastName, string role, CancellationToken cancellationToken);

    /// <summary>Checks credentials and applies lockout on failures.</summary>
    /// <param name="email">Email.</param>
    /// <param name="password">Password.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The outcome.</returns>
    Task<CredentialCheck> CheckCredentialsAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>Finds a user by id.</summary>
    /// <param name="userId">User id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The account, or <see langword="null"/>.</returns>
    Task<UserAccount?> FindByIdAsync(Guid userId, CancellationToken cancellationToken);

    /// <summary>Updates a user's names.</summary>
    /// <param name="userId">User id.</param>
    /// <param name="firstName">First name.</param>
    /// <param name="lastName">Last name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when saved.</returns>
    /// <exception cref="Common.Exceptions.NotFoundException">The user does not exist.</exception>
    Task UpdateNamesAsync(Guid userId, string firstName, string lastName, CancellationToken cancellationToken);
}
