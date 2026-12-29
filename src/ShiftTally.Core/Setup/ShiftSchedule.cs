namespace ShiftTally.Core.Setup;

/// <summary>Các khung ghi của một ca, xếp theo giờ và không chồng nhau (R02).</summary>
public sealed class ShiftSchedule
{
    private ShiftSchedule(IReadOnlyList<SlotTime> slots) => Slots = slots;

    public IReadOnlyList<SlotTime> Slots { get; }

    public static Result<ShiftSchedule> Create(IEnumerable<SlotTime> slots)
    {
        var ordered = slots.OrderBy(slot => slot.StartMinute).ToArray();

        if (ordered.Length == 0)
        {
            return Result<ShiftSchedule>.Failure(ErrorCodes.InvalidRequest);
        }

        // Đã xếp theo giờ bắt đầu nên chỉ cần so mỗi khung với khung ngay trước nó.
        for (var i = 1; i < ordered.Length; i++)
        {
            if (ordered[i].StartMinute < ordered[i - 1].EndMinute)
            {
                return Result<ShiftSchedule>.Failure(ErrorCodes.TimeSlotsOverlap);
            }
        }

        return new ShiftSchedule(ordered);
    }

    /// <summary>
    /// R03: tìm ngày sản xuất của ca đang chạy tại <paramref name="now"/>.
    /// Giờ nghỉ giữa hai khung vẫn thuộc ca. Trả về null khi ca không chạy.
    /// </summary>
    public DateOnly? FindProductionDate(DateTimeOffset now, TimeZoneInfo timeZone)
    {
        var localDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, timeZone).DateTime);

        // Khung có thể bắt đầu hôm sau rồi kéo qua nửa đêm, nên lùi tối đa hai ngày.
        for (var daysBack = 0; daysBack <= 2; daysBack++)
        {
            var date = localDate.AddDays(-daysBack);
            var startsAt = Slots[0].GetPeriod(date, timeZone).StartsAt;
            var endsAt = Slots[^1].GetPeriod(date, timeZone).EndsAt;

            if (now >= startsAt && now < endsAt)
            {
                return date;
            }
        }

        return null;
    }
}
