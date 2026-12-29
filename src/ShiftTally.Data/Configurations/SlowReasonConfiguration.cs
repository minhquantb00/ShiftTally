using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

internal sealed class SlowReasonConfiguration() : FactoryEntityConfiguration<SlowReason>("slow_reasons")
{
    protected override void ConfigureEntity(EntityTypeBuilder<SlowReason> builder)
    {
        builder.Property(reason => reason.Name).HasMaxLength(100);
        builder.HasIndex(reason => new { reason.FactoryId, reason.Name })
            .IsUnique()
            .HasDatabaseName("ux_slow_reasons_name");
    }
}
