namespace PocketStore.Domain.Exceptions;

/// <summary>Raised when a value does not satisfy an entity invariant (required, length, range).</summary>
public sealed class DomainValidationException : DomainException
{
    /// <summary>Initializes a new instance with a message.</summary>
    /// <param name="message">A description of the invalid value.</param>
    public DomainValidationException(string message)
        : base(message)
    {
    }
}
