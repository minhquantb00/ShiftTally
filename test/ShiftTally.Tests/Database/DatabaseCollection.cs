namespace ShiftTally.Tests.Database;

/// <summary>Các kiểm thử database dùng chung một lần dựng bảng và chạy lần lượt.</summary>
[CollectionDefinition(Name)]
public sealed class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Database";
}
