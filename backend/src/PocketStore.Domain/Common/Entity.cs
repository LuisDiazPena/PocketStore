namespace PocketStore.Domain.Common;

/// <summary>
/// Base type for every persisted entity: a time-ordered <see cref="Guid"/> identity plus UTC audit timestamps.
/// </summary>
/// <remarks>
/// <see cref="CreatedAt"/> and <see cref="UpdatedAt"/> are written by the persistence audit interceptor,
/// never by domain code, so they have no public mutators.
/// </remarks>
public abstract class Entity
{
    /// <summary>Initializes a new entity with a sequential (version 7) identifier.</summary>
    protected Entity()
        : this(Guid.CreateVersion7())
    {
    }

    /// <summary>Initializes a new entity with a well-known identifier (used by singletons).</summary>
    /// <param name="id">The identifier to assign.</param>
    protected Entity(Guid id)
    {
        Id = id;
    }

    /// <summary>Gets the entity identifier.</summary>
    public Guid Id { get; private set; }

    /// <summary>Gets the UTC instant the entity was first persisted.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Gets the UTC instant the entity was last persisted.</summary>
    public DateTime UpdatedAt { get; private set; }
}
