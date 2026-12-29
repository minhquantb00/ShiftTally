namespace ShiftTally.Core.Planning;

/// <summary>Line chạy mã hàng nào trong một ca, và mục tiêu của từng khung.</summary>
public sealed class ProductionPlan : FactoryEntity
{
    private readonly List<SlotTarget> _slotTargets = [];

    private ProductionPlan()
    {
    }

    private ProductionPlan(
        Guid factoryId, Guid lineId, DateOnly productionDate, Guid shiftId, Guid productId)
        : base(factoryId)
    {
        LineId = lineId;
        ProductionDate = productionDate;
        ShiftId = shiftId;
        ProductId = productId;
    }

    public Guid LineId { get; private set; }

    public DateOnly ProductionDate { get; private set; }

    public Guid ShiftId { get; private set; }

    public Guid ProductId { get; private set; }

    /// <summary>Để phát hiện hai người sửa cùng lúc.</summary>
    public int Version { get; private set; } = 1;

    public IReadOnlyList<SlotTarget> SlotTargets => _slotTargets;

    /// <summary>Luôn tính từ các khung, không lưu riêng, nên hai số không thể lệch nhau.</summary>
    public long ShiftTarget => _slotTargets.Sum(slot => (long)slot.TargetQuantity);

    public static Result<ProductionPlan> Create(
        Guid factoryId,
        Guid lineId,
        DateOnly productionDate,
        Guid shiftId,
        Guid productId,
        IReadOnlyDictionary<Guid, int> targetsByTimeSlotId)
    {
        if (targetsByTimeSlotId.Count == 0 || targetsByTimeSlotId.Values.Any(target => target < 0))
        {
            return Result<ProductionPlan>.Failure(ErrorCodes.InvalidRequest);
        }

        var plan = new ProductionPlan(factoryId, lineId, productionDate, shiftId, productId);

        plan._slotTargets.AddRange(targetsByTimeSlotId.Select(
            target => new SlotTarget(factoryId, plan.Id, target.Key, target.Value)));

        return plan;
    }
}
