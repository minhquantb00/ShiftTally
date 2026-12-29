using Microsoft.EntityFrameworkCore;

namespace ShiftTally.Data;

public static class DatabaseMigrator
{
    /// <summary>Tạo hoặc nâng cấp các bảng. Phải dùng tài khoản shifttally_owner.</summary>
    public static async Task MigrateAsync(string ownerConnectionString, CancellationToken cancellationToken = default)
    {
        var options = new DbContextOptionsBuilder<ShiftTallyDbContext>().UseNpgsql(ownerConnectionString).Options;
        await using var dbContext = new ShiftTallyDbContext(options, new FactoryContext());
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
