using ShiftTally.Core;
using ShiftTally.Core.Planning;

namespace ShiftTally.Tests.Planning;

public class ProductionPlanTests
{
    [Fact]
    public void Shift_target_is_sum_of_slot_targets()
    {
        var plan = CreatePlan(150, 150, 0).Value;

        Assert.Equal(300, plan.ShiftTarget);
        Assert.All(plan.SlotTargets, slot => Assert.Equal((plan.Id, plan.FactoryId), (slot.PlanId, slot.FactoryId)));
    }

    [Fact]
    public void Negative_target_is_rejected()
    {
        Assert.Equal(ErrorCodes.InvalidRequest, CreatePlan(150, -1).ErrorCode);
    }

    [Fact]
    public void Plan_without_slots_is_rejected()
    {
        Assert.Equal(ErrorCodes.InvalidRequest, CreatePlan().ErrorCode);
    }

    private static Result<ProductionPlan> CreatePlan(params int[] targets) =>
        ProductionPlan.Create(
            Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 12, 29), Guid.NewGuid(), Guid.NewGuid(),
            targets.ToDictionary(_ => Guid.NewGuid()));
}
