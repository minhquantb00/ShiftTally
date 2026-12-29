using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ShiftTally.Data;

/// <summary>
/// Báo mã xưởng cho PostgreSQL ngay khi transaction bắt đầu, để Row-Level Security lọc dữ liệu.
/// Đọc hoặc ghi ngoài transaction thì không thấy dòng nào.
/// </summary>
internal sealed class FactoryTransactionInterceptor : DbTransactionInterceptor
{
    public static readonly FactoryTransactionInterceptor Instance = new();

    public override DbTransaction TransactionStarted(
        DbConnection connection, TransactionEndEventData eventData, DbTransaction result)
    {
        using var command = CreateCommand(connection, eventData, result);
        command?.ExecuteNonQuery();
        return result;
    }

    public override async ValueTask<DbTransaction> TransactionStartedAsync(
        DbConnection connection,
        TransactionEndEventData eventData,
        DbTransaction result,
        CancellationToken cancellationToken = default)
    {
        await using var command = CreateCommand(connection, eventData, result);

        if (command is not null)
        {
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        return result;
    }

    private static DbCommand? CreateCommand(
        DbConnection connection, TransactionEndEventData eventData, DbTransaction transaction)
    {
        if (eventData.Context is not ShiftTallyDbContext { CurrentFactoryId: { } factoryId })
        {
            return null;
        }

        var command = connection.CreateCommand();
        command.Transaction = transaction;

        // Tham số true: chỉ có hiệu lực trong transaction này, nên kết nối dùng lại không mang mã xưởng cũ.
        command.CommandText = "select set_config('app.factory_id', @factoryId, true)";

        var parameter = command.CreateParameter();
        parameter.ParameterName = "factoryId";
        parameter.Value = factoryId.ToString();
        command.Parameters.Add(parameter);

        return command;
    }
}
