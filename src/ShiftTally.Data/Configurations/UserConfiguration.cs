using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Users;

namespace ShiftTally.Data.Configurations;

internal sealed class UserConfiguration() : FactoryEntityConfiguration<User>("users")
{
    protected override void ConfigureEntity(EntityTypeBuilder<User> builder)
    {
        IsReferenced(builder);
        builder.Property(user => user.Name).HasMaxLength(100);
        builder.Property(user => user.LoginName).HasMaxLength(100);
        builder.Property(user => user.SecretHash).HasMaxLength(200);

        // Lưu tên vai trò thay cho số, để thêm vai trò mới không làm đổi nghĩa dữ liệu cũ.
        builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(30);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "ck_users_role", "role in ('TeamLeader', 'QualityController', 'Supervisor', 'FactoryManager')");
            table.HasCheckConstraint(
                "ck_users_login_name", "(role in ('Supervisor', 'FactoryManager')) = (login_name is not null)");
        });

        // Duy nhất trên toàn hệ thống: lúc đăng nhập chưa biết là xưởng nào.
        builder.HasIndex(user => user.LoginName).IsUnique().HasDatabaseName("ux_users_login_name");
    }
}
