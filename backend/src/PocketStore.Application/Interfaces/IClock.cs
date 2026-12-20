namespace PocketStore.Application.Interfaces;

/// <summary>
/// Abstracts the current time so services and persistence can be tested deterministically.
/// </summary>
public interface IClock
{
    /// <summary>
    /// Gets the current instant in UTC.
    /// </summary>
    DateTime UtcNow { get; }
}
