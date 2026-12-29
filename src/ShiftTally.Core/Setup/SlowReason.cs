namespace ShiftTally.Core.Setup;

/// <summary>Lý do chậm, ví dụ Chờ vật tư.</summary>
public sealed class SlowReason : FactoryEntity
{
    private SlowReason()
    {
    }

    public SlowReason(Guid factoryId, string name, int sortOrder = 0)
        : base(factoryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        SortOrder = sortOrder;
    }

    public string Name { get; private set; } = "";

    public int SortOrder { get; private set; }

    public bool IsActive { get; private set; } = true;
}
