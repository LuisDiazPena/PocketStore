namespace PocketStore.Application.Interfaces;

/// <summary>Commits tracked changes and runs explicit transactions inside the provider's retry strategy.</summary>
public interface IUnitOfWork
{
    /// <summary>Saves tracked changes.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the changes are saved.</returns>
    /// <exception cref="Common.Exceptions.ConflictException">A concurrency token or unique index rejected the write.</exception>
    Task SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Runs <paramref name="operation"/> in one transaction. The operation may run more than once on transient
    /// failures, so it must load everything it needs itself; tracked state is cleared before each attempt.
    /// The transaction commits only if the operation returns; any exception rolls it back.
    /// </summary>
    /// <typeparam name="T">The result type.</typeparam>
    /// <param name="operation">The work to run; it should call <see cref="SaveChangesAsync"/> itself.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The operation's result.</returns>
    Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken);
}
