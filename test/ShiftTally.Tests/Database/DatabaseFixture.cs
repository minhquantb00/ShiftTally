using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ShiftTally.Core.Setup;
using ShiftTally.Data;
using ShiftTally.Data.Development;
using ShiftTally.Web.Commands;

namespace ShiftTally.Tests.Database;

/// <summary>
/// Dựng lại các bảng trong database shifttally_test một lần cho mỗi lần chạy kiểm thử.
/// Mỗi kiểm thử tự tạo xưởng riêng nên không ảnh hưởng nhau.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    public string OwnerConnectionString { get; } = GetTestConnectionString(ConnectionNames.Owner);

    public string AppConnectionString { get; } = GetTestConnectionString(ConnectionNames.App);

    public async Task InitializeAsync()
    {
        await ExecuteAsOwnerAsync("drop schema public cascade; create schema public;");
        await DatabaseMigrator.MigrateAsync(OwnerConnectionString);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    /// <summary>Kết nối như phần mềm thật: tài khoản shifttally_app, chịu Row-Level Security.</summary>
    public ShiftTallyDbContext CreateAppContext(Guid? factoryId, string? connectionString = null) =>
        CreateContext(connectionString ?? AppConnectionString, factoryId);

    public async Task<TestFactory> CreateFactoryAsync()
    {
        var factory = new Factory(Guid.NewGuid(), "Xưởng kiểm thử", "Asia/Ho_Chi_Minh");
        var shift = new Shift(factory.Id, "Ca đêm");
        var slot = new TimeSlot(factory.Id, shift.Id, "Đ1",
            SlotTime.Create(new TimeOnly(0, 0), new TimeOnly(2, 0), dayOffset: 1, breakMinutes: 10).Value);
        var line = new Line(factory.Id, "Line 1");
        var product = new Product(factory.Id, "A12", "Mã hàng A12");

        await using (var ownerContext = CreateContext(OwnerConnectionString, factory.Id))
        {
            ownerContext.Add(factory);
            await ownerContext.SaveChangesAsync();
        }

        await using var appContext = CreateAppContext(factory.Id);
        appContext.AddRange(shift, slot, line, product);
        await appContext.SaveChangesAsync();

        return new TestFactory(factory.Id, line.Id, shift.Id, slot.Id, product.Id);
    }

    public async Task ExecuteAsOwnerAsync(string sql)
    {
        await using var connection = new NpgsqlConnection(OwnerConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private static ShiftTallyDbContext CreateContext(string connectionString, Guid? factoryId)
    {
        var factoryContext = new FactoryContext();

        if (factoryId is not null)
        {
            factoryContext.SetFactory(factoryId.Value);
        }

        return new ShiftTallyDbContext(
            new DbContextOptionsBuilder<ShiftTallyDbContext>().UseNpgsql(connectionString).Options, factoryContext);
    }

    private static string GetTestConnectionString(string name)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(typeof(DatabaseCommands).Assembly)
            .AddEnvironmentVariables()
            .Build();

        // Luôn đổi sang database kiểm thử, vì các bảng ở đó bị xóa và dựng lại.
        return new NpgsqlConnectionStringBuilder(DatabaseCommands.GetConnectionString(configuration, name))
        {
            Database = DevelopmentDatabase.TestDatabaseName
        }.ConnectionString;
    }
}
