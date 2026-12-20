using Microsoft.AspNetCore.Identity;

namespace PocketStore.Infrastructure.Identity;

/// <summary>
/// Identity user with a Guid key. Domain entities reference it only by <c>UserId</c>.
/// </summary>
public sealed class ApplicationUser : IdentityUser<Guid>
{
    /// <summary>Maximum length of first and last names.</summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// Initializes a new user with a sortable version 7 identifier.
    /// </summary>
    public ApplicationUser()
    {
        Id = Guid.CreateVersion7();
        SecurityStamp = Guid.NewGuid().ToString();
    }

    /// <summary>Gets or sets the first name.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Gets or sets the last name.</summary>
    public string LastName { get; set; } = string.Empty;
}
