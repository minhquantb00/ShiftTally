using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ShiftTally.Core;
using ShiftTally.Core.Planning;
using ShiftTally.Core.Setup;
using ShiftTally.Core.Users;

namespace ShiftTally.Data;

public sealed partial class ShiftTallyDbContext : DbContext
{
    private readonly FactoryContext _factoryContext;

    public ShiftTallyDbContext(DbContextOptions<ShiftTallyDbContext> options, FactoryContext factoryContext)
        : base(options)
    {
        _factoryContext = factoryContext;

        // Mặc định EF Core không mở transaction khi chỉ lưu một dòng. PostgreSQL khi đó chưa biết mã xưởng
        // và sẽ từ chối ghi.
        Database.AutoTransactionBehavior = AutoTransactionBehavior.Always;
    }

    public DbSet<Factory> Factories => Set<Factory>();

    public DbSet<Line> Lines => Set<Line>();

    public DbSet<Shift> Shifts => Set<Shift>();

    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<SlowReason> SlowReasons => Set<SlowReason>();

    public DbSet<DefectType> DefectTypes => Set<DefectType>();

    public DbSet<ProductionPlan> ProductionPlans => Set<ProductionPlan>();

    public DbSet<SlotTarget> SlotTargets => Set<SlotTarget>();

    public DbSet<User> Users => Set<User>();

    public DbSet<UserLine> UserLines => Set<UserLine>();

    internal Guid? CurrentFactoryId => _factoryContext.FactoryId;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.AddInterceptors(FactoryTransactionInterceptor.Instance);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShiftTallyDbContext).Assembly);

        // Lớp lọc thứ nhất. Lớp thứ hai là Row-Level Security trong migration.
        modelBuilder.Entity<Factory>().HasQueryFilter(factory => factory.Id == CurrentFactoryId);
        FilterByFactory<Line>(modelBuilder);
        FilterByFactory<Shift>(modelBuilder);
        FilterByFactory<TimeSlot>(modelBuilder);
        FilterByFactory<Product>(modelBuilder);
        FilterByFactory<SlowReason>(modelBuilder);
        FilterByFactory<DefectType>(modelBuilder);
        FilterByFactory<ProductionPlan>(modelBuilder);
        FilterByFactory<SlotTarget>(modelBuilder);
        FilterByFactory<User>(modelBuilder);
        FilterByFactory<UserLine>(modelBuilder);

        UseSnakeCaseColumns(modelBuilder);
    }

    private void FilterByFactory<T>(ModelBuilder modelBuilder)
        where T : FactoryEntity =>
        modelBuilder.Entity<T>().HasQueryFilter(entity => entity.FactoryId == CurrentFactoryId);

    private static void UseSnakeCaseColumns(ModelBuilder modelBuilder)
    {
        var properties = modelBuilder.Model.GetEntityTypes().SelectMany(entity => entity.GetProperties()
            .Concat(entity.GetComplexProperties().SelectMany(complex => complex.ComplexType.GetProperties())));

        foreach (var property in properties)
        {
            property.SetColumnName(WordStart().Replace(property.Name, "_$0").ToLowerInvariant());
        }
    }

    [GeneratedRegex("(?<!^)[A-Z]")]
    private static partial Regex WordStart();
}
