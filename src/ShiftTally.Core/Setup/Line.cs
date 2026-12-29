using System.Security.Cryptography;

namespace ShiftTally.Core.Setup;

public sealed class Line : FactoryEntity
{
    private const int QrTokenLength = 32;

    private Line()
    {
    }

    public Line(Guid factoryId, string name, int sortOrder = 0)
        : base(factoryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        SortOrder = sortOrder;

        // 32 ký tự hex là 128 bit ngẫu nhiên: không đoán được mã của line khác.
        QrToken = RandomNumberGenerator.GetHexString(QrTokenLength, lowercase: true);
    }

    public string Name { get; private set; } = "";

    public string QrToken { get; private set; } = "";

    public int SortOrder { get; private set; }

    /// <summary>R12: ngừng dùng thay cho xóa.</summary>
    public bool IsActive { get; private set; } = true;
}
