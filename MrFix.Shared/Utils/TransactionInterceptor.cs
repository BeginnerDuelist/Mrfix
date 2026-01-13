using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MrFix.Shared.Utils;

public class TransactionInterceptor : Microsoft.EntityFrameworkCore.Diagnostics.DbTransactionInterceptor
{

    public override DbTransaction TransactionStarted(
        DbConnection connection,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEndEventData eventData,
        DbTransaction result)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n[TRANSACTION] BEGIN TRANSACTION");
        Console.ForegroundColor = originalColor;
        return base.TransactionStarted(connection, eventData, result);
    }

    public override InterceptionResult TransactionCommitting(
        DbTransaction transaction,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEventData eventData,
        InterceptionResult result)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n[TRANSACTION] COMMIT");
        Console.ForegroundColor = originalColor;
        return base.TransactionCommitting(transaction, eventData, result);
    }

    public override void TransactionCommitted(
        DbTransaction transaction,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEndEventData eventData)
    {
        Console.WriteLine("\n[TRANSACTION] Transaction committed successfully");
        base.TransactionCommitted(transaction, eventData);
    }

    public override InterceptionResult TransactionRollingBack(
        DbTransaction transaction,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEventData eventData,
        InterceptionResult result)
    {
        Console.WriteLine("\n[TRANSACTION] ROLLBACK");
        return base.TransactionRollingBack(transaction, eventData, result);
    }

    public override void TransactionRolledBack(
        DbTransaction transaction,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEndEventData eventData)
    {
        Console.WriteLine("\n[TRANSACTION] Transaction rolled back successfully");
        base.TransactionRolledBack(transaction, eventData);
    }

    public override ValueTask<DbTransaction> TransactionStartedAsync(
        DbConnection connection,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEndEventData eventData,
        DbTransaction result,
        CancellationToken cancellationToken = default)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n[TRANSACTION] BEGIN TRANSACTION (Async)");
        Console.ForegroundColor = originalColor;
        return base.TransactionStartedAsync(connection, eventData, result, cancellationToken);
    }

    public override ValueTask<InterceptionResult> TransactionCommittingAsync(
        DbTransaction transaction,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEventData eventData,
        InterceptionResult result,
        CancellationToken cancellationToken = default)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n[TRANSACTION] COMMIT (Async)");
        Console.ForegroundColor = originalColor;
        return base.TransactionCommittingAsync(transaction, eventData, result, cancellationToken);
    }

    public override Task TransactionCommittedAsync(
        DbTransaction transaction,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine("\n[TRANSACTION] Transaction committed successfully (Async)");
        return base.TransactionCommittedAsync(transaction, eventData, cancellationToken);
    }

    public override ValueTask<InterceptionResult> TransactionRollingBackAsync(
        DbTransaction transaction,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEventData eventData,
        InterceptionResult result,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine("\n[TRANSACTION] ROLLBACK (Async)");
        return base.TransactionRollingBackAsync(transaction, eventData, result, cancellationToken);
    }

    public override Task TransactionRolledBackAsync(
        DbTransaction transaction,
        Microsoft.EntityFrameworkCore.Diagnostics.TransactionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine("\n[TRANSACTION] Transaction rolled back successfully (Async)");
        return base.TransactionRolledBackAsync(transaction, eventData, cancellationToken);
    }
}

