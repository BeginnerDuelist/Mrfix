using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MrFix.Shared.Utils;

public class SqlCommandInterceptor : Microsoft.EntityFrameworkCore.Diagnostics.DbCommandInterceptor
{

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        Microsoft.EntityFrameworkCore.Diagnostics.CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        LogCommand(command);
        return base.ReaderExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        Microsoft.EntityFrameworkCore.Diagnostics.CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        LogCommand(command);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command,
        Microsoft.EntityFrameworkCore.Diagnostics.CommandEventData eventData,
        InterceptionResult<int> result)
    {
        LogCommand(command);
        return base.NonQueryExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command,
        Microsoft.EntityFrameworkCore.Diagnostics.CommandEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        LogCommand(command);
        return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }

    private void LogCommand(DbCommand command)
    {
        string commandText = command.CommandText;
        
        // Build parameter values string
        List<string> parameterValues = new();
        foreach (DbParameter parameter in command.Parameters)
        {
            string parameterName = parameter.ParameterName;
            object? parameterValue = parameter.Value;
            string valueString;
            
            if (parameterValue == null || parameterValue == DBNull.Value)
            {
                valueString = "NULL";
            }
            else if (parameterValue is string str)
            {
                valueString = $"'{str.Replace("'", "''")}'";
            }
            else if (parameterValue is DateTime dateTime)
            {
                valueString = $"'{dateTime:yyyy-MM-dd HH:mm:ss}'";
            }
            else if (parameterValue is bool boolValue)
            {
                valueString = boolValue ? "TRUE" : "FALSE";
            }
            else if (parameterValue is int || parameterValue is long || parameterValue is decimal || parameterValue is double || parameterValue is float)
            {
                valueString = parameterValue.ToString() ?? "NULL";
            }
            else
            {
                valueString = $"'{parameterValue.ToString()?.Replace("'", "''")}'";
            }
            
            parameterValues.Add($"{parameterName} = {valueString}");
        }

        Console.WriteLine($"\n[SQL] {commandText}");
        if (parameterValues.Any())
        {
            Console.WriteLine($"\n[Parameters] {string.Join(", ", parameterValues)}");
        }
    }
}

