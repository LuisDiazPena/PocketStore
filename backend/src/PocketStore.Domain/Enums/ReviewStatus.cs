namespace PocketStore.Domain.Enums;

/// <summary>Moderation state of a product review.</summary>
public enum ReviewStatus
{
    /// <summary>Waiting for moderation.</summary>
    Pending = 0,

    /// <summary>Visible and counted in the product rating.</summary>
    Approved = 1,

    /// <summary>Hidden by a moderator.</summary>
    Rejected = 2,
}
