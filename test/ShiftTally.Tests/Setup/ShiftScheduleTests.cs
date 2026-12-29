using ShiftTally.Core;
using ShiftTally.Core.Setup;

namespace ShiftTally.Tests.Setup;

public class ShiftScheduleTests
{
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    private static readonly TimeZoneInfo VietnamTime =
        TimeZoneInfo.CreateCustomTimeZone("UTC+7", VietnamOffset, "UTC+7", "UTC+7");

    [Fact]
    [Trait("TC", "DD-01-TC01")]
    public void R02_adjacent_slots_are_accepted_and_ordered()
    {
        var result = ShiftSchedule.Create([Slot(10, 12), Slot(15, 17), Slot(8, 10), Slot(13, 15)]);

        Assert.True(result.IsSuccess);
        Assert.Equal(new[] { 8, 10, 13, 15 }, result.Value.Slots.Select(slot => slot.StartTime.Hour));
    }

    [Fact]
    public void R01_shift_can_have_eight_hourly_slots()
    {
        var result = ShiftSchedule.Create(Enumerable.Range(8, 8).Select(hour => Slot(hour, hour + 1)));

        Assert.Equal(8, result.Value.Slots.Count);
    }

    [Fact]
    [Trait("TC", "DD-01-TC02")]
    public void R02_overlapping_slots_are_rejected()
    {
        var second = SlotTime.Create(new TimeOnly(9, 30), new TimeOnly(11, 0)).Value;

        Assert.Equal(ErrorCodes.TimeSlotsOverlap, ShiftSchedule.Create([Slot(8, 10), second]).ErrorCode);
    }

    [Fact]
    public void R02_slot_inside_another_slot_is_rejected()
    {
        Assert.Equal(ErrorCodes.TimeSlotsOverlap, ShiftSchedule.Create([Slot(8, 12), Slot(9, 10)]).ErrorCode);
    }

    [Fact]
    public void R02_overlap_across_midnight_is_rejected()
    {
        var result = ShiftSchedule.Create([Slot(23, 1), Slot(0, 2, dayOffset: 1)]);

        Assert.Equal(ErrorCodes.TimeSlotsOverlap, result.ErrorCode);
    }

    [Fact]
    public void Shift_without_slots_is_rejected()
    {
        Assert.Equal(ErrorCodes.InvalidRequest, ShiftSchedule.Create([]).ErrorCode);
    }

    [Theory]
    [Trait("TC", "DD-08-TC06")]
    [InlineData(29, 21, 59, null)]
    [InlineData(29, 22, 0, 29)]
    [InlineData(30, 1, 30, 29)]
    [InlineData(30, 5, 59, 29)]
    [InlineData(30, 6, 0, null)]
    [InlineData(30, 22, 0, 30)]
    public void R03_night_shift_belongs_to_day_it_starts(int day, int hour, int minute, int? expectedDay)
    {
        var nightShift = ShiftSchedule.Create(
            [Slot(22, 0), Slot(0, 2, dayOffset: 1), Slot(2, 4, dayOffset: 1), Slot(4, 6, dayOffset: 1)]).Value;

        var now = new DateTimeOffset(2026, 12, day, hour, minute, 0, VietnamOffset);

        Assert.Equal(expectedDay, nightShift.FindProductionDate(now, VietnamTime)?.Day);
    }

    [Fact]
    public void Break_between_slots_still_belongs_to_shift()
    {
        var dayShift = ShiftSchedule.Create([Slot(8, 12), Slot(13, 17)]).Value;
        var lunch = new DateTimeOffset(2026, 12, 29, 12, 30, 0, VietnamOffset);

        Assert.Equal(new DateOnly(2026, 12, 29), dayShift.FindProductionDate(lunch, VietnamTime));
    }

    private static SlotTime Slot(int startHour, int endHour, int dayOffset = 0) =>
        SlotTime.Create(new TimeOnly(startHour, 0), new TimeOnly(endHour, 0), dayOffset).Value;
}
