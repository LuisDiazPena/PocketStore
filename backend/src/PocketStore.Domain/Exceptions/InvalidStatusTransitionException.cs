namespace PocketStore.Domain.Exceptions;

/// <summary>Raised when a state machine is asked for a transition that is not allowed.</summary>
public sealed class InvalidStatusTransitionException : DomainException
{
    /// <summary>Initializes a new instance describing the rejected transition.</summary>
    /// <param name="entity">The entity whose status was changing.</param>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    public InvalidStatusTransitionException(string entity, string from, string to)
        : base($"{entity} cannot change from {from} to {to}.")
    {
        From = from;
        To = to;
    }

    /// <summary>Gets the current status.</summary>
    public string From { get; }

    /// <summary>Gets the requested status.</summary>
    public string To { get; }
}
