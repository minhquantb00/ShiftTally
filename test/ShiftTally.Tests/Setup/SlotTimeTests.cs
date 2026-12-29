using ShiftTally.Core;
using ShiftTally.Core.Setup;

namespace ShiftTally.Tests.Setup;

public class SlotTimeTests
{
    // Múi giờ cố định, để kiểm thử không phụ thuộc dữ liệu múi giờ của máy.
    private static readonly TimeZoneInfo VietnamTime =
        TimeZoneInfo.CreateCustomTimeZone("UTC+7", TimeSpan.FromHours(7), "UTC+7", "UTC+7");

    [Theory]
    [InlineData(8, 0, 10, 0, 120)]
    [InlineData(8, 0, 9, 0, 60)]
    [InlineData(7, 30, 8, 15, 45)]
    [InlineData(22, 0, 0, 0, 120)]
    [InlineData(23, 0, 1, 0, 120)]
    public void R01_slot_can_have_any_length(
        int startHour, int startMinute, int endHour, int endMinute, int expectedMinutes)
    {
        var slot = SlotTime.Create(new TimeOnly(startHour, startMinute), new TimeOnly(endHour, endMinute)).Value;

        Assert.Equal(expectedMinutes, slot.WorkingMinutes);
    }

    [Theory]
    [InlineData(0, 120)]
    [InlineData(10, 110)]
    [InlineData(119, 1)]
    public void Break_is_not_working_time(int breakMinutes, int expectedMinutes)
    {
        var slot = SlotTime.Create(new TimeOnly(8, 0), new TimeOnly(10, 0), breakMinutes: breakMinutes).Value;

        Assert.Equal(expectedMinutes, slot.WorkingMinutes);
    }

    [Theory]
    [Trait("TC", "DD-01-TC05")]
    [InlineData(-1)]
    [InlineData(120)]
    [InlineData(121)]
    public void Break_as_long_as_slot_is_rejected(int breakMinutes)
    {
        var result = SlotTime.Create(new TimeOnly(8, 0), new TimeOnly(10, 0), breakMinutes: breakMinutes);

        Assert.Equal(ErrorCodes.InvalidBreakMinutes, result.ErrorCode);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void Day_offset_other_than_0_or_1_is_rejected(int dayOffset)
    {
        var result = SlotTime.Create(new TimeOnly(8, 0), new TimeOnly(10, 0), dayOffset);

        Assert.Equal(ErrorCodes.InvalidRequest, result.ErrorCode);
    }

    [Fact]
    [Trait("TC", "DD-01-TC03")]
    public void R03_slot_after_midnight_keeps_production_date_of_shift_start()
    {
        var slot = SlotTime.Create(new TimeOnly(0, 0), new TimeOnly(2, 0), dayOffset: 1).Value;

        var period = slot.GetPeriod(new DateOnly(2026, 12, 29), VietnamTime);

        // 30/12 00:00 giờ Việt Nam là 29/12 17:00 UTC.
        Assert.Equal(new DateTimeOffset(2026, 12, 29, 17, 0, 0, TimeSpan.Zero), period.StartsAt);
        Assert.Equal(new DateTimeOffset(2026, 12, 29, 19, 0, 0, TimeSpan.Zero), period.EndsAt);
        Assert.Equal(TimeSpan.Zero, period.StartsAt.Offset);
    }

    [Fact]
    public void Slot_ending_at_midnight_ends_on_next_day()
    {
        var slot = SlotTime.Create(new TimeOnly(22, 0), new TimeOnly(0, 0)).Value;

        var period = slot.GetPeriod(new DateOnly(2026, 12, 29), VietnamTime);

        Assert.Equal(new DateTimeOffset(2026, 12, 30, 0, 0, 0, TimeSpan.FromHours(7)), period.EndsAt);
    }
}
