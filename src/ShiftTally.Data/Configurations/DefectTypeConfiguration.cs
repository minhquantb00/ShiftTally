using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

internal sealed class DefectTypeConfiguration() : FactoryEntityConfiguration<DefectType>("defect_types")
{
    protected override void ConfigureEntity(EntityTypeBuilder<DefectType> builder)
    {
        builder.Property(type => type.Name).HasMaxLength(100);
        builder.HasIndex(type => new { type.FactoryId, type.Name })
            .IsUnique()
            .HasDatabaseName("ux_defect_types_name");
    }
}
