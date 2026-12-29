namespace ShiftTally.Core.Users;

/// <summary>Tổ trưởng phụ trách line nào.</summary>
public sealed class UserLine : FactoryEntity
{
    private UserLine()
    {
    }

    public UserLine(Guid factoryId, Guid userId, Guid lineId)
        : base(factoryId)
    {
        UserId = userId;
        LineId = lineId;
    }

    public Guid UserId { get; private set; }

    public Guid LineId { get; private set; }
}
