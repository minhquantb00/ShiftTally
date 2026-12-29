using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Planning;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

internal sealed class SlotTargetConfiguration() : FactoryEntityConfiguration<SlotTarget>("slot_targets")
{
    protected override void ConfigureEntity(EntityTypeBuilder<SlotTarget> builder)
    {
        HasFactoryReference<TimeSlot>(builder, nameof(SlotTarget.TimeSlotId), "time_slot");
        builder.ToTable(table => table.HasCheckConstraint("ck_slot_targets_target_quantity", "target_quantity >= 0"));
        builder.HasIndex(target => new { target.FactoryId, target.PlanId, target.TimeSlotId })
            .IsUnique()
            .HasDatabaseName("ux_slot_targets_slot");
        builder.HasIndex(target => new { target.FactoryId, target.TimeSlotId })
            .HasDatabaseName("ix_slot_targets_time_slot");
    }
}
