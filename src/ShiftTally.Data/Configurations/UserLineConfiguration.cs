using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Setup;
using ShiftTally.Core.Users;

namespace ShiftTally.Data.Configurations;

internal sealed class UserLineConfiguration() : FactoryEntityConfiguration<UserLine>("user_lines")
{
    protected override void ConfigureEntity(EntityTypeBuilder<UserLine> builder)
    {
        HasFactoryReference<User>(builder, nameof(UserLine.UserId), "user");
        HasFactoryReference<Line>(builder, nameof(UserLine.LineId), "line");
        builder.HasIndex(userLine => new { userLine.FactoryId, userLine.UserId, userLine.LineId })
            .IsUnique()
            .HasDatabaseName("ux_user_lines_line");
        builder.HasIndex(userLine => new { userLine.FactoryId, userLine.LineId })
            .HasDatabaseName("ix_user_lines_line");
    }
}
