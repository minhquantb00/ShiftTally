namespace ShiftTally.Core.Planning;

/// <summary>Mục tiêu của một khung trong kế hoạch.</summary>
public sealed class SlotTarget : FactoryEntity
{
    private SlotTarget()
    {
    }

    internal SlotTarget(Guid factoryId, Guid planId, Guid timeSlotId, int targetQuantity)
        : base(factoryId)
    {
        PlanId = planId;
        TimeSlotId = timeSlotId;
        TargetQuantity = targetQuantity;
    }

    public Guid PlanId { get; private set; }

    public Guid TimeSlotId { get; private set; }

    public int TargetQuantity { get; private set; }
}
