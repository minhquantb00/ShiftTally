namespace ShiftTally.Core.Setup;

/// <summary>Giờ của một khung ghi, tính theo ngày sản xuất (R01, R03).</summary>
public sealed record SlotTime
{
    private const int MinutesPerDay = 24 * 60;

    private SlotTime(TimeOnly startTime, TimeOnly endTime, int dayOffset, int breakMinutes)
    {
        StartTime = startTime;
        EndTime = endTime;
        DayOffset = dayOffset;
        BreakMinutes = breakMinutes;
    }

    public TimeOnly StartTime { get; }

    public TimeOnly EndTime { get; }

    /// <summary>0 nếu khung bắt đầu trong ngày sản xuất, 1 nếu bắt đầu vào ngày hôm sau.</summary>
    public int DayOffset { get; }

    public int BreakMinutes { get; }

    /// <summary>Số phút từ 00:00 của ngày sản xuất đến lúc khung bắt đầu.</summary>
    public int StartMinute => DayOffset * MinutesPerDay + MinuteOfDay(StartTime);

    public int EndMinute => StartMinute + DurationMinutes;

    public int WorkingMinutes => DurationMinutes - BreakMinutes;

    // Giờ kết thúc nhỏ hơn hoặc bằng giờ bắt đầu nghĩa là khung kéo sang ngày kế tiếp.
    private int DurationMinutes
    {
        get
        {
            var minutes = MinuteOfDay(EndTime) - MinuteOfDay(StartTime);
            return minutes > 0 ? minutes : minutes + MinutesPerDay;
        }
    }

    public static Result<SlotTime> Create(
        TimeOnly startTime, TimeOnly endTime, int dayOffset = 0, int breakMinutes = 0)
    {
        if (dayOffset is not (0 or 1) || !IsWholeMinute(startTime) || !IsWholeMinute(endTime))
        {
            return Result<SlotTime>.Failure(ErrorCodes.InvalidRequest);
        }

        var slotTime = new SlotTime(startTime, endTime, dayOffset, breakMinutes);

        return breakMinutes < 0 || breakMinutes >= slotTime.DurationMinutes
            ? Result<SlotTime>.Failure(ErrorCodes.InvalidBreakMinutes)
            : slotTime;
    }

    /// <summary>Thời điểm thật (UTC) của khung trong một ngày sản xuất.</summary>
    public SlotPeriod GetPeriod(DateOnly productionDate, TimeZoneInfo timeZone) =>
        new(ToUtc(productionDate, StartMinute, timeZone), ToUtc(productionDate, EndMinute, timeZone));

    private static DateTimeOffset ToUtc(DateOnly date, int minute, TimeZoneInfo timeZone)
    {
        var local = date.ToDateTime(TimeOnly.MinValue).AddMinutes(minute);
        return new DateTimeOffset(local, timeZone.GetUtcOffset(local)).ToUniversalTime();
    }

    private static int MinuteOfDay(TimeOnly time) => time.Hour * 60 + time.Minute;

    private static bool IsWholeMinute(TimeOnly time) => time.Ticks % TimeSpan.TicksPerMinute == 0;
}
