using System.Security.Cryptography;
using Npgsql;

namespace ShiftTally.Data.Development;

/// <summary>Tạo tài khoản và database trên máy lập trình viên. Không dùng cho máy chủ thật.</summary>
public static class DevelopmentDatabase
{
    public const string DatabaseName = "shifttally";
    public const string TestDatabaseName = "shifttally_test";

    private const string OwnerRole = "shifttally_owner";
    private const string AppRole = "shifttally_app";

    /// <summary>
    /// Chạy lại được nhiều lần: tài khoản có sẵn thì đổi mật khẩu, database có sẵn thì giữ nguyên dữ liệu.
    /// </summary>
    /// <param name="adminConnectionString">Kết nối bằng tài khoản postgres.</param>
    public static async Task<DevelopmentConnections> CreateAsync(
        string adminConnectionString, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(adminConnectionString);
        await connection.OpenAsync(cancellationToken);

        var ownerPassword = await SetUpRoleAsync(connection, OwnerRole, cancellationToken);
        var appPassword = await SetUpRoleAsync(connection, AppRole, cancellationToken);

        await SetUpDatabaseAsync(connection, DatabaseName, cancellationToken);
        await SetUpDatabaseAsync(connection, TestDatabaseName, cancellationToken);

        return new DevelopmentConnections(
            BuildConnectionString(adminConnectionString, OwnerRole, ownerPassword),
            BuildConnectionString(adminConnectionString, AppRole, appPassword));
    }

    private static async Task<string> SetUpRoleAsync(
        NpgsqlConnection connection, string role, CancellationToken cancellationToken)
    {
        // Lệnh tạo tài khoản không nhận tham số. Mật khẩu chỉ gồm chữ số hex nên ghép vào an toàn.
        var password = RandomNumberGenerator.GetHexString(32, lowercase: true);
        var exists = await ExistsAsync(
            connection, "select exists (select 1 from pg_roles where rolname = $1)", role, cancellationToken);

        await ExecuteAsync(
            connection,
            $"{(exists ? "alter" : "create")} role {role} login nosuperuser nobypassrls password '{password}'",
            cancellationToken);

        return password;
    }

    private static async Task SetUpDatabaseAsync(
        NpgsqlConnection connection, string database, CancellationToken cancellationToken)
    {
        var exists = await ExistsAsync(
            connection, "select exists (select 1 from pg_database where datname = $1)", database, cancellationToken);

        await ExecuteAsync(
            connection,
            exists ? $"alter database {database} owner to {OwnerRole}" : $"create database {database} owner {OwnerRole}",
            cancellationToken);
    }

    private static async Task<bool> ExistsAsync(
        NpgsqlConnection connection, string sql, string name, CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.Add(new NpgsqlParameter { Value = name });
        return await command.ExecuteScalarAsync(cancellationToken) is true;
    }

    private static async Task ExecuteAsync(
        NpgsqlConnection connection, string sql, CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string BuildConnectionString(string adminConnectionString, string role, string password) =>
        new NpgsqlConnectionStringBuilder(adminConnectionString)
        {
            Database = DatabaseName,
            Username = role,
            Password = password
        }.ConnectionString;
}
