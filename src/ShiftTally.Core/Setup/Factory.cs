namespace ShiftTally.Core.Setup;

/// <summary>Xưởng: ranh giới tách dữ liệu giữa các khách hàng.</summary>
public sealed class Factory
{
    public const int DefaultSlowThresholdPercent = 85;

    public Factory(
        Guid id, string name, string timeZone, int slowThresholdPercent = DefaultSlowThresholdPercent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(timeZone);
        ArgumentOutOfRangeException.ThrowIfLessThan(slowThresholdPercent, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(slowThresholdPercent, 100);

        Id = id;
        Name = name.Trim();
        TimeZone = timeZone;
        SlowThresholdPercent = slowThresholdPercent;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    /// <summary>Tên múi giờ IANA, ví dụ Asia/Ho_Chi_Minh.</summary>
    public string TimeZone { get; private set; }

    public int SlowThresholdPercent { get; private set; }
}
