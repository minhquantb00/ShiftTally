namespace ShiftTally.Core.Setup;

public sealed class Shift : FactoryEntity
{
    private Shift()
    {
    }

    public Shift(Guid factoryId, string name, int sortOrder = 0)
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
