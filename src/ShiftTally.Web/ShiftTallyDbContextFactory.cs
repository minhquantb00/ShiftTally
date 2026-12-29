using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ShiftTally.Data;

namespace ShiftTally.Web;

/// <summary>Chỉ dùng cho lệnh dotnet ef khi tạo migration, không kết nối tới database.</summary>
public sealed class ShiftTallyDbContextFactory : IDesignTimeDbContextFactory<ShiftTallyDbContext>
{
    public ShiftTallyDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<ShiftTallyDbContext>().UseNpgsql("Host=localhost").Options, new FactoryContext());
}
