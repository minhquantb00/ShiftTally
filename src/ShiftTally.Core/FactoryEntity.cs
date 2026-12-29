namespace ShiftTally.Core;

/// <summary>Dữ liệu thuộc về đúng một xưởng.</summary>
public abstract class FactoryEntity
{
    /// <summary>Dành cho EF Core khi đọc từ database.</summary>
    protected FactoryEntity()
    {
    }

    protected FactoryEntity(Guid factoryId)
    {
        Id = Guid.CreateVersion7();
        FactoryId = factoryId;
    }

    public Guid Id { get; private set; }

    public Guid FactoryId { get; private set; }
}
