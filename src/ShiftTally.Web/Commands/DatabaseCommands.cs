using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration.UserSecrets;
using Npgsql;
using ShiftTally.Data;
using ShiftTally.Data.Development;
using ShiftTally.Web.Security;

namespace ShiftTally.Web.Commands;

/// <summary>Các lệnh chạy một lần rồi thoát, ví dụ: dotnet run --project src/ShiftTally.Web -- migrate</summary>
public static class DatabaseCommands
{
    private static readonly JsonSerializerOptions IndentedJson = new() { WriteIndented = true };

    /// <returns>Mã thoát, hoặc null nếu tham số không phải là lệnh.</returns>
    public static async Task<int?> TryRunAsync(string[] args, IConfiguration configuration, IHostEnvironment environment)
    {
        switch (args.FirstOrDefault())
        {
            case "migrate":
                await DatabaseMigrator.MigrateAsync(GetConnectionString(configuration, ConnectionNames.Owner));
                Console.WriteLine("Đã cập nhật các bảng.");
                return 0;

            case "setup-dev":
                return await SetUpDevelopmentAsync(environment);

            default:
                return null;
        }
    }

    public static string GetConnectionString(IConfiguration configuration, string name) =>
        configuration.GetConnectionString(name)
        ?? throw new InvalidOperationException(
            $"Chưa có chuỗi kết nối '{name}'. Trên máy phát triển, hãy chạy: "
            + "dotnet run --project src/ShiftTally.Web -- setup-dev");

    private static async Task<int> SetUpDevelopmentAsync(IHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
        {
            Console.Error.WriteLine("Lệnh này chỉ dùng trên máy phát triển.");
            return 1;
        }

        Console.Write("Mật khẩu của tài khoản postgres (gõ không hiện gì): ");
        var admin = new NpgsqlConnectionStringBuilder
        {
            Host = "localhost",
            Port = 5432,
            Database = "postgres",
            Username = "postgres",
            Password = ReadPassword()
        };
        Console.WriteLine();

        DevelopmentConnections connections;

        try
        {
            connections = await DevelopmentDatabase.CreateAsync(admin.ConnectionString);
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.InvalidPassword)
        {
            Console.Error.WriteLine("Mật khẩu chưa đúng. Chạy lại lệnh này để thử lại.");
            return 1;
        }

        SaveUserSecrets(connections);
        Console.WriteLine("1/3 Đã tạo hai tài khoản database và lưu kết nối vào user-secrets.");

        await DatabaseMigrator.MigrateAsync(connections.Owner);
        Console.WriteLine("2/3 Đã tạo các bảng.");

        var lines = await SampleData.EnsureCreatedAsync(
            connections.Owner, DateOnly.FromDateTime(DateTime.Today), new SecretHasher().Hash);
        Console.WriteLine("3/3 Đã có xưởng mẫu, người dùng mẫu và kế hoạch hôm nay.");
        PrintSampleLogins(lines);
        return 0;
    }

    private static void PrintSampleLogins(IReadOnlyList<SampleLine> lines)
    {
        Console.WriteLine();
        Console.WriteLine("Để thử, chạy: dotnet run --project src/ShiftTally.Web");
        Console.WriteLine($"Tổ trưởng và QC (PIN {SampleData.Pin}):");

        foreach (var line in lines)
        {
            Console.WriteLine($"  {line.Name}: http://localhost:5080/l/{line.QrToken}");
        }

        Console.WriteLine($"Quản đốc và quản lý (mật khẩu {SampleData.Password}): http://localhost:5080/login");
        Console.WriteLine($"  Tên đăng nhập: {SampleData.SupervisorLogin} hoặc {SampleData.ManagerLogin}");
    }

    private static string ReadPassword()
    {
        if (Console.IsInputRedirected)
        {
            return Console.ReadLine() ?? "";
        }

        var password = new StringBuilder();

        while (Console.ReadKey(intercept: true) is var key && key.Key != ConsoleKey.Enter)
        {
            if (key.Key == ConsoleKey.Backspace)
            {
                password.Length = Math.Max(0, password.Length - 1);
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
            }
        }

        return password.ToString();
    }

    private static void SaveUserSecrets(DevelopmentConnections connections)
    {
        var secretsId = Assembly.GetExecutingAssembly().GetCustomAttribute<UserSecretsIdAttribute>()!.UserSecretsId;
        var path = PathHelper.GetSecretsPathFromSecretsId(secretsId);

        // Giữ lại các giá trị khác đã có trong file.
        var secrets = File.Exists(path) ? JsonNode.Parse(File.ReadAllText(path))!.AsObject() : [];
        secrets[$"ConnectionStrings:{ConnectionNames.Owner}"] = connections.Owner;
        secrets[$"ConnectionStrings:{ConnectionNames.App}"] = connections.App;

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, secrets.ToJsonString(IndentedJson));
    }
}
