namespace ShiftTally.Core.Quality;

/// <summary>Một lần phát hiện hàng lỗi. Một khung có thể có nhiều lần.</summary>
public sealed class DefectEntry
{
    private readonly List<DefectRepair> _repairs = [];

    private DefectEntry()
    {
    }

    public Guid Id { get; private init; }

    public Guid LineId { get; private init; }

    public DateOnly ProductionDate { get; private init; }

    public Guid TimeSlotId { get; private init; }

    public Guid ProductId { get; private init; }

    public Guid DefectTypeId { get; private init; }

    public int Quantity { get; private init; }

    public Guid EnteredBy { get; private init; }

    public DateTimeOffset EnteredAt { get; private init; }

    public VoidRecord? Voided { get; private set; }

    public IReadOnlyList<DefectRepair> Repairs => _repairs;

    public int RepairedQuantity => _repairs.Where(repair => repair.Voided is null).Sum(repair => repair.Quantity);

    public int RemainingQuantity => Quantity - RepairedQuantity;

    public static Result<DefectEntry> Create(
        Guid id,
        Guid lineId,
        DateOnly productionDate,
        Guid timeSlotId,
        Guid productId,
        Guid defectTypeId,
        int quantity,
        Guid enteredBy,
        DateTimeOffset enteredAt)
    {
        if (quantity < 1)
        {
            return Result<DefectEntry>.Failure(ErrorCodes.InvalidDefectQuantity);
        }

        return new DefectEntry
        {
            Id = id,
            LineId = lineId,
            ProductionDate = productionDate,
            TimeSlotId = timeSlotId,
            ProductId = productId,
            DefectTypeId = defectTypeId,
            Quantity = quantity,
            EnteredBy = enteredBy,
            EnteredAt = enteredAt
        };
    }

    /// <summary>R15: ghi số hàng đã sửa đạt, không vượt quá số còn lại.</summary>
    public Result<DefectRepair> RecordRepair(
        Guid repairId, int quantity, Guid repairedBy, DateTimeOffset repairedAt)
    {
        // Xét gửi lại trước số còn lại, vì lần gửi đầu đã được trừ rồi.
        if (_repairs.Find(repair => repair.Id == repairId) is { } existing)
        {
            return existing.Quantity == quantity
                ? existing
                : Result<DefectRepair>.Failure(ErrorCodes.EntryIdReused);
        }

        if (Voided is not null)
        {
            return Result<DefectRepair>.Failure(ErrorCodes.DefectVoided);
        }

        if (quantity < 1)
        {
            return Result<DefectRepair>.Failure(ErrorCodes.InvalidDefectQuantity);
        }

        if (quantity > RemainingQuantity)
        {
            return Result<DefectRepair>.Failure(ErrorCodes.RepairExceedsDefects);
        }

        var repair = new DefectRepair(repairId, Id, quantity, repairedBy, repairedAt);
        _repairs.Add(repair);
        return repair;
    }

    /// <summary>Hủy lượt ghi nhầm. Hủy lại lần nữa thì giữ nguyên người và giờ hủy đầu tiên.</summary>
    public Result<VoidRecord> Void(string? reason, Guid voidedBy, DateTimeOffset voidedAt)
    {
        if (Voided is not null)
        {
            return Voided;
        }

        if (RepairedQuantity > 0)
        {
            return Result<VoidRecord>.Failure(ErrorCodes.DefectHasRepairs);
        }

        var record = VoidRecord.Create(reason, voidedBy, voidedAt);

        if (record.IsSuccess)
        {
            Voided = record.Value;
        }

        return record;
    }
}
