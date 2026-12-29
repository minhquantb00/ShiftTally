using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

internal sealed class FactoryConfiguration : IEntityTypeConfiguration<Factory>
{
    public void Configure(EntityTypeBuilder<Factory> builder)
    {
        builder.ToTable("factories", table => table.HasCheckConstraint(
            "ck_factories_slow_threshold_percent", "slow_threshold_percent between 1 and 100"));

        builder.HasKey(factory => factory.Id).HasName("pk_factories");
        builder.Property(factory => factory.Id).ValueGeneratedNever();
        builder.Property(factory => factory.Name).HasMaxLength(200);
        builder.Property(factory => factory.TimeZone).HasMaxLength(64);
    }
}
