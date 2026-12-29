namespace ShiftTally.Tests.Web;

/// <summary>Đồng hồ chỉnh được, để không phải chờ thật 5 phút hay 12 giờ.</summary>
public sealed class TestClock : TimeProvider
{
    private TimeSpan _offset;

    public void Advance(TimeSpan duration) => _offset += duration;

    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + _offset;
}
