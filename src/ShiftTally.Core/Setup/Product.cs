namespace ShiftTally.Core.Setup;

public sealed class Product : FactoryEntity
{
    private Product()
    {
    }

    public Product(Guid factoryId, string code, string name)
        : base(factoryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Code = code.Trim();
        Name = name.Trim();
    }

    public string Code { get; private set; } = "";

    public string Name { get; private set; } = "";

    public bool IsActive { get; private set; } = true;
}
