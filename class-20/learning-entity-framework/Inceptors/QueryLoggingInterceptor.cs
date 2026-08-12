using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace learning_entity_framework.Inceptors;

public class QueryLoggingInterceptor : DbCommandInterceptor
{
    public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"Executing SQL Command: {command.CommandText}");
        return await base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override async ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"Executed SQL Command: {command.CommandText}");
        return await base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }
}