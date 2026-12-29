using Microsoft.EntityFrameworkCore;
using Npgsql;
using ShiftTally.Core.Planning;
using ShiftTally.Core.Setup;
using ShiftTally.Data;
using ShiftTally.Data.Development;

namespace ShiftTally.Tests.Database;

[Collection(DatabaseCollection.Name)]
public class SetupTablesTests(DatabaseFixture database)
{
    private static readonly DateOnly Today = new(2026, 12, 29);

    [Fact]
    public void Migrations_match_the_model()
    {
        using var context = database.CreateAppContext(factoryId: null);

        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task Migrating_twice_changes_nothing()
    {
        await DatabaseMigrator.MigrateAsync(database.OwnerConnectionString);
    }

    [Fact]
    public async Task R03_time_slot_keeps_its_times()
    {
        var factory = await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factory.Id);
        await using var transaction = await context.Database.BeginTransactionAsync();
        var slot = await context.TimeSlots.SingleAsync();

        Assert.Equal(
            SlotTime.Create(new TimeOnly(0, 0), new TimeOnly(2, 0), dayOffset: 1, breakMinutes: 10).Value, slot.Time);
        Assert.Equal(110, slot.Time.WorkingMinutes);
    }

    [Fact]
    [Trait("TC", "DD-01-TC08")]
    public async Task Two_factories_can_use_the_same_line_name()
    {
        // CreateFactoryAsync đặt tên "Line 1" cho mọi xưởng.
        var factoryA = await database.CreateFactoryAsync();
        var factoryB = await database.CreateFactoryAsync();

        Assert.NotEqual(factoryA.LineId, factoryB.LineId);
    }

    [Fact]
    public async Task Line_name_is_unique_within_factory()
    {
        var factory = await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factory.Id);
        context.Add(new Line(factory.Id, "Line 1"));

        Assert.Equal("ux_lines_name", (await SaveAndGetDatabaseErrorAsync(context)).ConstraintName);
    }

    [Fact]
    public async Task Time_slot_name_can_be_reused_after_old_slot_is_retired()
    {
        var factory = await database.CreateFactoryAsync();
        var newTime = SlotTime.Create(new TimeOnly(1, 0), new TimeOnly(3, 0), dayOffset: 1).Value;

        await using (var context = database.CreateAppContext(factory.Id))
        {
            context.Add(new TimeSlot(factory.Id, factory.ShiftId, "Đ1", newTime));
            Assert.Equal("ux_time_slots_name", (await SaveAndGetDatabaseErrorAsync(context)).ConstraintName);
        }

        await database.ExecuteAsOwnerAsync(
            $"update time_slots set is_active = false where id = '{factory.TimeSlotId}'");

        await using (var context = database.CreateAppContext(factory.Id))
        {
            context.Add(new TimeSlot(factory.Id, factory.ShiftId, "Đ1", newTime));
            Assert.Equal(1, await context.SaveChangesAsync());
        }
    }

    [Theory]
    [InlineData("factories")]
    [InlineData("lines")]
    [InlineData("shifts")]
    [InlineData("time_slots")]
    [InlineData("products")]
    [InlineData("slow_reasons")]
    [InlineData("defect_types")]
    public async Task R12_app_account_cannot_delete_setup_data(string table)
    {
        await using var connection = new NpgsqlConnection(database.AppConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand($"delete from {table}", connection);

        var error = await Assert.ThrowsAsync<PostgresException>(() => command.ExecuteNonQueryAsync());

        Assert.Equal(PostgresErrorCodes.InsufficientPrivilege, error.SqlState);
    }

    [Fact]
    public async Task Plan_is_saved_with_slot_targets_and_can_be_deleted()
    {
        var factory = await database.CreateFactoryAsync();

        await using (var context = database.CreateAppContext(factory.Id))
        {
            context.Add(CreatePlan(factory, 150));
            await context.SaveChangesAsync();
        }

        await using (var context = database.CreateAppContext(factory.Id))
        {
            await using var transaction = await context.Database.BeginTransactionAsync();
            var plan = await context.ProductionPlans.Include(item => item.SlotTargets).SingleAsync();

            Assert.Equal((Today, 150L, 1), (plan.ProductionDate, plan.ShiftTarget, plan.Version));
            Assert.Equal(factory.TimeSlotId, Assert.Single(plan.SlotTargets).TimeSlotId);

            context.Remove(plan);
            await context.SaveChangesAsync();

            Assert.Empty(await context.SlotTargets.ToListAsync());
        }
    }

    [Fact]
    public async Task Same_line_shift_and_product_cannot_have_two_plans()
    {
        var factory = await database.CreateFactoryAsync();

        await using var context = database.CreateAppContext(factory.Id);
        context.AddRange(CreatePlan(factory, 150), CreatePlan(factory, 200));

        Assert.Equal("ux_production_plans_line_shift", (await SaveAndGetDatabaseErrorAsync(context)).ConstraintName);
    }

    [Fact]
    public async Task Sample_data_can_be_created_twice()
    {
        await SampleData.EnsureCreatedAsync(database.OwnerConnectionString, Today, secret => secret);
        await SampleData.EnsureCreatedAsync(database.OwnerConnectionString, Today, secret => secret);
        await SampleData.EnsureCreatedAsync(database.OwnerConnectionString, Today.AddDays(1), secret => secret);

        await using var context = database.CreateAppContext(SampleData.FactoryId);
        await using var transaction = await context.Database.BeginTransactionAsync();

        Assert.Equal(3, await context.Lines.CountAsync());
        Assert.Equal(4, await context.TimeSlots.CountAsync());

        var plans = await context.ProductionPlans
            .Include(plan => plan.SlotTargets)
            .Where(plan => plan.ProductionDate == Today)
            .ToListAsync();
        Assert.Equal([360L, 520L, 600L], plans.Select(plan => plan.ShiftTarget).Order());
        Assert.Equal(6, await context.ProductionPlans.CountAsync());
    }

    private static ProductionPlan CreatePlan(TestFactory factory, int target) =>
        ProductionPlan.Create(
            factory.Id, factory.LineId, Today, factory.ShiftId, factory.ProductId,
            new Dictionary<Guid, int> { [factory.TimeSlotId] = target }).Value;

    private static async Task<PostgresException> SaveAndGetDatabaseErrorAsync(ShiftTallyDbContext context)
    {
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        return Assert.IsType<PostgresException>(exception.InnerException);
    }
}
