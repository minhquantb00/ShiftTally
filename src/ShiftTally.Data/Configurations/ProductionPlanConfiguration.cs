using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Planning;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

internal sealed class ProductionPlanConfiguration() : FactoryEntityConfiguration<ProductionPlan>("production_plans")
{
    protected override void ConfigureEntity(EntityTypeBuilder<ProductionPlan> builder)
    {
        HasFactoryReference<Line>(builder, nameof(ProductionPlan.LineId), "line");
        HasFactoryReference<Shift>(builder, nameof(ProductionPlan.ShiftId), "shift");
        HasFactoryReference<Product>(builder, nameof(ProductionPlan.ProductId), "product");

        builder.Ignore(plan => plan.ShiftTarget);
        builder.Property(plan => plan.Version).IsConcurrencyToken();

        builder.HasMany(plan => plan.SlotTargets)
            .WithOne()
            .HasForeignKey(target => new { target.FactoryId, target.PlanId })
            .HasPrincipalKey(plan => new { plan.FactoryId, plan.Id })
            .HasConstraintName("fk_slot_targets_plan")
            .OnDelete(DeleteBehavior.Cascade);
        IsReferenced(builder);

        builder.HasIndex(plan => new { plan.FactoryId, plan.LineId, plan.ProductionDate, plan.ShiftId, plan.ProductId })
            .IsUnique()
            .HasDatabaseName("ux_production_plans_line_shift");
        builder.HasIndex(plan => new { plan.FactoryId, plan.ProductionDate })
            .HasDatabaseName("ix_production_plans_date");
        builder.HasIndex(plan => new { plan.FactoryId, plan.ShiftId }).HasDatabaseName("ix_production_plans_shift");
        builder.HasIndex(plan => new { plan.FactoryId, plan.ProductId }).HasDatabaseName("ix_production_plans_product");
    }
}
