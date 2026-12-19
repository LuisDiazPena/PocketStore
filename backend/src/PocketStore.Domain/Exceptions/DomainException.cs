namespace PocketStore.Domain.Exceptions;

/// <summary>Base type for every business-rule violation raised by the domain.</summary>
public class DomainException : Exception
{
    /// <summary>Initializes a new instance with a message.</summary>
    /// <param name="message">A description of the violated rule.</param>
    public DomainException(string message)
        : base(message)
    {
    }
}
