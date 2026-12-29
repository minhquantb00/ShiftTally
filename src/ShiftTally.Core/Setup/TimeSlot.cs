namespace ShiftTally.Core.Setup;

/// <summary>Khung ghi của một ca, ví dụ Q1.</summary>
public sealed class TimeSlot : FactoryEntity
{
    // EF Core gán Time ngay sau khi tạo; constructor này không dùng ở nơi khác.
    private TimeSlot() => Time = null!;

    public TimeSlot(Guid factoryId, Guid shiftId, string name, SlotTime time)
        : base(factoryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        ShiftId = shiftId;
        Name = name.Trim();
        Time = time;
    }

    public Guid ShiftId { get; private set; }

    public string Name { get; private set; } = "";

    public SlotTime Time { get; private set; }

    public bool IsActive { get; private set; } = true;
}
