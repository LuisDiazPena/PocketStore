using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Application.Interfaces;

namespace PocketStore.Infrastructure.Persistence;

/// <summary>EF Core unit of work: maps database conflicts to application exceptions and runs retriable transactions.</summary>
internal sealed class UnitOfWork(PocketStoreDbContext db) : IUnitOfWork
{
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;
    private const int ForeignKeyViolation = 547;

    /// <inheritdoc />
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("The record was changed by someone else. Reload it and try again.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: UniqueIndexViolation or UniqueConstraintViolation })
        {
            throw new DuplicateKeyException();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: ForeignKeyViolation })
        {
            throw new ConflictException("The record is still referenced by other data.");
        }
    }

    /// <inheritdoc />
    public Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(operation);
        if (db.Database.CurrentTransaction is not null)
        {
            return operation(cancellationToken);
        }

        // Retry-on-failure forbids user transactions outside the strategy (D-028), so the whole unit is the retriable block.
        var strategy = db.Database.CreateExecutionStrategy();
        return strategy.ExecuteAsync(
            operation,
            async (op, ct) =>
            {
                db.ChangeTracker.Clear();
                await using var transaction = await db.Database.BeginTransactionAsync(ct);
                var result = await op(ct);
                await transaction.CommitAsync(ct);
                return result;
            },
            cancellationToken);
    }
}
