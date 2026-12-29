namespace ShiftTally.Core.Quality;

/// <summary>Một lần ghi hàng đã sửa và kiểm tra đạt.</summary>
public sealed class DefectRepair
{
    internal DefectRepair(
        Guid id, Guid defectEntryId, int quantity, Guid repairedBy, DateTimeOffset repairedAt)
    {
        Id = id;
        DefectEntryId = defectEntryId;
        Quantity = quantity;
        RepairedBy = repairedBy;
        RepairedAt = repairedAt;
    }

    public Guid Id { get; }

    public Guid DefectEntryId { get; }

    public int Quantity { get; }

    public Guid RepairedBy { get; }

    public DateTimeOffset RepairedAt { get; }

    public VoidRecord? Voided { get; private set; }

    public Result<VoidRecord> Void(string? reason, Guid voidedBy, DateTimeOffset voidedAt)
    {
        if (Voided is not null)
        {
            return Voided;
        }

        var record = VoidRecord.Create(reason, voidedBy, voidedAt);

        if (record.IsSuccess)
        {
            Voided = record.Value;
        }

        return record;
    }
}
