using Microsoft.EntityFrameworkCore;
using ShiftTally.Core.Planning;
using ShiftTally.Core.Setup;
using ShiftTally.Core.Users;

namespace ShiftTally.Data.Development;

/// <summary>Xưởng mẫu để phát triển khi chưa có trang quản lý. Không phải dữ liệu của khách hàng.</summary>
public static class SampleData
{
    public static readonly Guid FactoryId = new("0190a000-0000-7000-8000-000000000001");

    private static readonly (string Line, string Product, int ShiftTarget)[] Plans =
        [("Line 1", "A12", 600), ("Line 2", "B07", 520), ("Line 3", "C03", 360)];

    // Chỉ có trong xưởng mẫu trên máy phát triển; lệnh setup-dev từ chối chạy ở môi trường khác.
    public const string Pin = "123456";
    public const string Password = "shifttally-dev";
    public const string SupervisorLogin = "quandoc";
    public const string ManagerLogin = "quanly";

    /// <summary>Tạo xưởng mẫu và người dùng nếu chưa có, và kế hoạch của ngày <paramref name="productionDate"/>.</summary>
    /// <param name="ownerConnectionString">Phần mềm không có quyền tạo xưởng, nên phải dùng tài khoản chủ bảng.</param>
    /// <param name="hashSecret">Hàm băm PIN và mật khẩu.</param>
    public static async Task<IReadOnlyList<SampleLine>> EnsureCreatedAsync(
        string ownerConnectionString,
        DateOnly productionDate,
        Func<string, string> hashSecret,
        CancellationToken cancellationToken = default)
    {
        var factoryContext = new FactoryContext();
        factoryContext.SetFactory(FactoryId);

        var options = new DbContextOptionsBuilder<ShiftTallyDbContext>().UseNpgsql(ownerConnectionString).Options;
        await using var dbContext = new ShiftTallyDbContext(options, factoryContext);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (!await dbContext.Factories.AnyAsync(cancellationToken))
        {
            AddSetup(dbContext);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await dbContext.Users.AnyAsync(cancellationToken))
        {
            await AddUsersAsync(dbContext, hashSecret, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await dbContext.ProductionPlans.AnyAsync(plan => plan.ProductionDate == productionDate, cancellationToken))
        {
            await AddPlansAsync(dbContext, productionDate, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var lines = await dbContext.Lines
            .OrderBy(line => line.SortOrder)
            .Select(line => new SampleLine(line.Name, line.QrToken))
            .ToListAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return lines;
    }

    private static void AddSetup(ShiftTallyDbContext dbContext)
    {
        dbContext.Add(new Factory(FactoryId, "Xưởng mẫu", "Asia/Ho_Chi_Minh"));

        var shift = new Shift(FactoryId, "Ca ngày");
        dbContext.Add(shift);
        dbContext.AddRange(
            CreateSlot(shift, "Q1", 8, 10),
            CreateSlot(shift, "Q2", 10, 12),
            CreateSlot(shift, "Q3", 13, 15),
            CreateSlot(shift, "Q4", 15, 17));

        for (var i = 0; i < Plans.Length; i++)
        {
            dbContext.Add(new Line(FactoryId, Plans[i].Line, i));
            dbContext.Add(new Product(FactoryId, Plans[i].Product, $"Mã hàng {Plans[i].Product}"));
        }

        string[] slowReasons = ["Chờ vật tư", "Hỏng máy", "Thiếu người", "Khác"];
        string[] defectTypes = ["Xước", "Móp", "Thiếu linh kiện", "Khác"];
        dbContext.AddRange(slowReasons.Select((name, index) => new SlowReason(FactoryId, name, index)));
        dbContext.AddRange(defectTypes.Select((name, index) => new DefectType(FactoryId, name, index)));
    }

    private static async Task AddUsersAsync(
        ShiftTallyDbContext dbContext, Func<string, string> hashSecret, CancellationToken cancellationToken)
    {
        string[] teamLeaders = ["Nam", "Hoa", "Tú"];
        var lineIds = await dbContext.Lines
            .OrderBy(line => line.SortOrder)
            .Select(line => line.Id)
            .ToListAsync(cancellationToken);

        foreach (var (name, lineId) in teamLeaders.Zip(lineIds))
        {
            var teamLeader = new User(FactoryId, name, UserRole.TeamLeader, null, hashSecret(Pin));
            dbContext.Add(teamLeader);
            dbContext.Add(new UserLine(FactoryId, teamLeader.Id, lineId));
        }

        dbContext.AddRange(
            new User(FactoryId, "Lan (QC)", UserRole.QualityController, null, hashSecret(Pin)),
            new User(FactoryId, "Quản đốc mẫu", UserRole.Supervisor, SupervisorLogin, hashSecret(Password)),
            new User(FactoryId, "Quản lý mẫu", UserRole.FactoryManager, ManagerLogin, hashSecret(Password)));
    }

    private static TimeSlot CreateSlot(Shift shift, string name, int startHour, int endHour) =>
        new(FactoryId, shift.Id, name, SlotTime.Create(new TimeOnly(startHour, 0), new TimeOnly(endHour, 0)).Value);

    private static async Task AddPlansAsync(
        ShiftTallyDbContext dbContext, DateOnly productionDate, CancellationToken cancellationToken)
    {
        var shift = await dbContext.Shifts.SingleAsync(item => item.Name == "Ca ngày", cancellationToken);
        var slots = (await dbContext.TimeSlots
                .Where(slot => slot.ShiftId == shift.Id && slot.IsActive)
                .ToListAsync(cancellationToken))
            .OrderBy(slot => slot.Time.StartMinute)
            .ToList();
        var lineIds = await dbContext.Lines.ToDictionaryAsync(line => line.Name, line => line.Id, cancellationToken);
        var productIds = await dbContext.Products.ToDictionaryAsync(
            product => product.Code, product => product.Id, cancellationToken);

        foreach (var (line, product, shiftTarget) in Plans)
        {
            var targets = SlotTargetCalculator.Calculate(
                shiftTarget, slots.Select(slot => slot.Time.WorkingMinutes).ToList());

            dbContext.Add(ProductionPlan.Create(
                FactoryId, lineIds[line], productionDate, shift.Id, productIds[product],
                slots.Zip(targets).ToDictionary(pair => pair.First.Id, pair => pair.Second)).Value);
        }
    }
}
