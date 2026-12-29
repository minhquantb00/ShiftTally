using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

internal sealed class ShiftConfiguration() : FactoryEntityConfiguration<Shift>("shifts")
{
    protected override void ConfigureEntity(EntityTypeBuilder<Shift> builder)
    {
        IsReferenced(builder);
        builder.Property(shift => shift.Name).HasMaxLength(100);
        builder.HasIndex(shift => new { shift.FactoryId, shift.Name }).IsUnique().HasDatabaseName("ux_shifts_name");
    }
}
