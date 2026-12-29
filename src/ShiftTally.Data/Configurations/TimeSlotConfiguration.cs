using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

internal sealed class TimeSlotConfiguration() : FactoryEntityConfiguration<TimeSlot>("time_slots")
{
    protected override void ConfigureEntity(EntityTypeBuilder<TimeSlot> builder)
    {
        IsReferenced(builder);
        HasFactoryReference<Shift>(builder, nameof(TimeSlot.ShiftId), "shift");
        builder.Property(slot => slot.Name).HasMaxLength(50);

        // SlotTime là các cột trong cùng bảng, không phải bảng riêng.
        builder.ComplexProperty(slot => slot.Time, time =>
        {
            time.Property(value => value.StartTime);
            time.Property(value => value.EndTime);
            time.Property(value => value.DayOffset);
            time.Property(value => value.BreakMinutes);
        });

        builder.ToTable(table =>
        {
            table.HasCheckConstraint("ck_time_slots_day_offset", "day_offset in (0, 1)");
            table.HasCheckConstraint("ck_time_slots_break_minutes", "break_minutes >= 0");
        });

        // Chỉ tính khung đang dùng: đổi giờ Q1 là ngừng Q1 cũ rồi tạo Q1 mới.
        builder.HasIndex(slot => new { slot.FactoryId, slot.ShiftId, slot.Name })
            .IsUnique()
            .HasFilter("is_active")
            .HasDatabaseName("ux_time_slots_name");
    }
}
