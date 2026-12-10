using System.Data;
using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Infrastructure.Database;
using Microsoft.Data.SqlClient;

namespace Market.Infrastructure.Common;

public sealed class TransactionService(
    DatabaseContext db)
    : ITransactionService
{
    public async Task ExecuteSerializableAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(operation);

        ct.ThrowIfCancellationRequested();

        // InMemory does not support relational transactions.
        if (db.Database.IsInMemory())
        {
            await operation(ct);
            return;
        }

        // Reject unsupported providers.
        if (!db.Database.IsSqlServer())
        {
            throw new InvalidOperationException(
                "Unsupported database provider.");
        }

        // Prevent accidental nested transactions.
        if (db.Database.CurrentTransaction is not null)
        {
            throw new InvalidOperationException(
                "A database transaction is already active.");
        }

        try
        {
            await using var transaction =
                await db.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    ct);

            await operation(ct);

            ct.ThrowIfCancellationRequested();

            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new MarketConflictException(
                "Podaci su u međuvremenu izmijenjeni. " +
                "Osvježite podatke i pokušajte ponovo.");
        }
        // SQL Server's execution strategy may wrap the deadlock more than once.
        catch (Exception ex) when (IsDeadlock(ex))
        {
            throw new MarketConflictException(
                "Došlo je do konflikta prilikom istovremene " +
                "obrade podataka. Osvježite podatke i pokušajte ponovo.");
        }
    }

    private static bool IsDeadlock(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is SqlException { Number: 1205 }) return true;
        }
        return false;
    }
}
