using Npgsql;

namespace ShiftTally.Data;

/// <summary>
/// Superuser, tài khoản có BYPASSRLS và chủ bảng đều bỏ qua Row-Level Security.
/// Chạy phần mềm bằng các tài khoản đó thì dữ liệu các xưởng không còn được tách ở database.
/// </summary>
public static class DatabaseRoleGuard
{
    private const string BypassesIsolationSql =
        """
        select role.rolsuper
            or role.rolbypassrls
            or exists (
                select 1
                from pg_class as relation
                join pg_namespace as namespace on namespace.oid = relation.relnamespace
                where namespace.nspname = 'public'
                  and relation.relkind in ('r', 'p')
                  and pg_has_role(current_user, relation.relowner, 'MEMBER'))
        from pg_roles as role
        where role.rolname = current_user
        """;

    public static async Task EnsureRestrictedAsync(
        string connectionString, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(BypassesIsolationSql, connection);

        if (await command.ExecuteScalarAsync(cancellationToken) is not false)
        {
            throw new InvalidOperationException(
                "Tài khoản database này bỏ qua lớp tách dữ liệu giữa các xưởng. "
                + "Hãy dùng tài khoản shifttally_app.");
        }
    }
}
