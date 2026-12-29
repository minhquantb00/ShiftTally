using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

internal sealed class LineConfiguration() : FactoryEntityConfiguration<Line>("lines")
{
    protected override void ConfigureEntity(EntityTypeBuilder<Line> builder)
    {
        IsReferenced(builder);
        builder.Property(line => line.Name).HasMaxLength(100);
        builder.Property(line => line.QrToken).HasMaxLength(64);
        builder.HasIndex(line => new { line.FactoryId, line.Name }).IsUnique().HasDatabaseName("ux_lines_name");

        // Duy nhất trên toàn hệ thống: lúc quét QR chưa biết là xưởng nào.
        builder.HasIndex(line => line.QrToken).IsUnique().HasDatabaseName("ux_lines_qr_token");
    }
}
