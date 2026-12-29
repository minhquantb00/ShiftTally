using ShiftTally.Core.Monitoring;
using ShiftTally.Core.Setup;

namespace ShiftTally.Tests.Monitoring;

public class SlotStatusRuleTests
{
    // Khung 08:00-10:00.
    private static readonly SlotPeriod Period = new(At(8, 0), At(10, 0));

    [Theory]
    [Trait("TC", "DD-08-TC01")]
    [Trait("TC", "DD-08-TC02")]
    [InlineData(7, 59, SlotStatus.NotStarted)]
    [InlineData(8, 0, SlotStatus.WaitingForEntry)]
    [InlineData(10, 14, SlotStatus.WaitingForEntry)]
    [InlineData(10, 15, SlotStatus.WaitingForEntry)]
    [InlineData(10, 16, SlotStatus.Missing)]
    public void R11_slot_without_entry_depends_on_time(int hour, int minute, SlotStatus expected)
    {
        Assert.Equal(expected, Determine(quantity: null, target: 150, At(hour, minute)));
    }

    [Fact]
    [Trait("TC", "DD-08-TC03")]
    public void R11_zero_is_slow_not_missing()
    {
        Assert.Equal(SlotStatus.Slow, Determine(quantity: 0, target: 150, At(12, 0)));
    }

    [Theory]
    [InlineData(118, SlotStatus.Slow)]
    [InlineData(128, SlotStatus.OnTarget)]
    [InlineData(152, SlotStatus.OnTarget)]
    public void R07_entered_slot_is_compared_with_threshold(int quantity, SlotStatus expected)
    {
        Assert.Equal(expected, Determine(quantity, target: 150, At(9, 0)));
    }

    [Theory]
    [Trait("TC", "DD-08-TC04")]
    [InlineData(null)]
    [InlineData(0)]
    public void R06_entered_slot_without_target_is_not_judged(int? target)
    {
        Assert.Equal(SlotStatus.Entered, Determine(quantity: 100, target, At(9, 0)));
    }

    private static SlotStatus Determine(int? quantity, int? target, DateTimeOffset now) =>
        SlotStatusRule.Determine(quantity, target, 85, Period, now, TimeSpan.FromMinutes(15));

    private static DateTimeOffset At(int hour, int minute) => new(2026, 12, 29, hour, minute, 0, TimeSpan.Zero);
}
