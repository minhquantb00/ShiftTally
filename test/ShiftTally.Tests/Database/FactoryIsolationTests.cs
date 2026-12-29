using Microsoft.EntityFrameworkCore;
using Npgsql;
using ShiftTally.Core.Planning;
using ShiftTally.Core.Setup;
using ShiftTally.Data;

namespace ShiftTally.Tests.Database;

[Collection(DatabaseCollection.Name)]
public class FactoryIsolationTests(DatabaseFixture database)
{
    [Fact]
    [Trait("TC", "CM-TC01")]
    public async Task Factory_cannot_find_line_of_another_factory()
    {
        var factoryA = await database.CreateFactoryAsync();
        var factoryB = await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factoryA.Id);
        await using var transaction = await context.Database.BeginTransactionAsync();

        Assert.NotNull(await context.Lines.SingleOrDefaultAsync(line => line.Id == factoryA.LineId));
        Assert.Null(await context.Lines.SingleOrDefaultAsync(line => line.Id == factoryB.LineId));
    }

    [Fact]
    [Trait("TC", "CM-TC02")]
    public async Task Database_still_filters_when_query_filter_is_ignored()
    {
        var factoryA = await database.CreateFactoryAsync();
        await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factoryA.Id);
        await using var transaction = await context.Database.BeginTransactionAsync();

        var lines = await context.Lines.IgnoreQueryFilters().ToListAsync();
        var factories = await context.Factories.IgnoreQueryFilters().ToListAsync();

        Assert.Equal(factoryA.LineId, Assert.Single(lines).Id);
        Assert.Equal(factoryA.Id, Assert.Single(factories).Id);
    }

    [Fact]
    [Trait("TC", "CM-TC03")]
    public async Task Nothing_is_visible_without_factory()
    {
        await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factoryId: null);
        await using var transaction = await context.Database.BeginTransactionAsync();

        Assert.Empty(await context.Lines.IgnoreQueryFilters().ToListAsync());
        Assert.Empty(await context.Factories.IgnoreQueryFilters().ToListAsync());
    }

    [Fact]
    public async Task Nothing_is_visible_outside_transaction()
    {
        var factory = await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factory.Id);

        Assert.Empty(await context.Lines.ToListAsync());
    }

    [Fact]
    [Trait("TC", "CM-TC04")]
    public async Task Reused_connection_does_not_keep_previous_factory()
    {
        var factoryA = await database.CreateFactoryAsync();
        var factoryB = await database.CreateFactoryAsync();

        // Chỉ cho một kết nối, nên yêu cầu sau chắc chắn dùng lại kết nối của yêu cầu trước.
        var onlyOneConnection = new NpgsqlConnectionStringBuilder(database.AppConnectionString)
        {
            MaxPoolSize = 1,
            ApplicationName = "CM-TC04"
        }.ConnectionString;

        Assert.Equal([factoryA.LineId], await ReadLineIdsAsync(factoryA.Id));
        Assert.Equal([factoryB.LineId], await ReadLineIdsAsync(factoryB.Id));
        Assert.Equal([], await ReadLineIdsAsync(factoryId: null));

        async Task<List<Guid>> ReadLineIdsAsync(Guid? factoryId)
        {
            await using var context = database.CreateAppContext(factoryId, onlyOneConnection);
            await using var transaction = await context.Database.BeginTransactionAsync();
            var ids = await context.Lines.IgnoreQueryFilters().Select(line => line.Id).ToListAsync();
            await transaction.CommitAsync();
            return ids;
        }
    }

    [Fact]
    [Trait("TC", "CM-TC05")]
    public async Task Plan_cannot_point_to_line_of_another_factory()
    {
        var factoryA = await database.CreateFactoryAsync();
        var factoryB = await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factoryA.Id);
        context.Add(ProductionPlan.Create(
            factoryA.Id, factoryB.LineId, new DateOnly(2026, 12, 29), factoryA.ShiftId, factoryA.ProductId,
            new Dictionary<Guid, int> { [factoryA.TimeSlotId] = 150 }).Value);

        var error = await SaveAndGetDatabaseErrorAsync(context);

        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, error.SqlState);
        Assert.Equal("fk_production_plans_line", error.ConstraintName);
    }

    [Fact]
    public async Task Factory_cannot_write_into_another_factory()
    {
        var factoryA = await database.CreateFactoryAsync();
        var factoryB = await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factoryA.Id);
        context.Add(new Line(factoryB.Id, "Line lạ"));

        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, (await SaveAndGetDatabaseErrorAsync(context)).SqlState);
    }

    [Fact]
    public async Task Factory_cannot_update_line_of_another_factory()
    {
        var factoryA = await database.CreateFactoryAsync();
        var factoryB = await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factoryA.Id);
        await using var transaction = await context.Database.BeginTransactionAsync();

        var changedRows = await context.Database.ExecuteSqlAsync(
            $"update lines set name = 'Bị đổi' where id = {factoryB.LineId}");

        Assert.Equal(0, changedRows);
    }

    [Fact]
    [Trait("TC", "CM-TC06")]
    public async Task Every_factory_table_has_row_level_security()
    {
        await using var connection = new NpgsqlConnection(database.OwnerConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            """
            select relation.relname,
                   relation.relrowsecurity
                   and exists (select 1 from pg_policy as policy where policy.polrelid = relation.oid)
            from pg_class as relation
            where relation.relnamespace = 'public'::regnamespace
              and relation.relkind = 'r'
              and relation.relname <> '__EFMigrationsHistory'
            """,
            connection);
        await using var reader = await command.ExecuteReaderAsync();

        var protectedByTable = new Dictionary<string, bool>();

        while (await reader.ReadAsync())
        {
            protectedByTable.Add(reader.GetString(0), reader.GetBoolean(1));
        }

        Assert.Equal(11, protectedByTable.Count);
        Assert.DoesNotContain(protectedByTable, table => !table.Value);
    }

    [Fact]
    [Trait("TC", "CM-TC07")]
    public async Task Startup_check_accepts_app_account_and_rejects_table_owner()
    {
        await DatabaseRoleGuard.EnsureRestrictedAsync(database.AppConnectionString);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => DatabaseRoleGuard.EnsureRestrictedAsync(database.OwnerConnectionString));
    }

    [Fact]
    public void Request_cannot_switch_factory()
    {
        var context = new FactoryContext();
        context.SetFactory(Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() => context.SetFactory(Guid.NewGuid()));
    }

    private static async Task<PostgresException> SaveAndGetDatabaseErrorAsync(ShiftTallyDbContext context)
    {
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        return Assert.IsType<PostgresException>(exception.InnerException);
    }
}
