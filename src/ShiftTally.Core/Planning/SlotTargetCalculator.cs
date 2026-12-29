namespace ShiftTally.Core.Planning;

/// <summary>Chia mục tiêu của ca cho các khung theo số phút làm việc.</summary>
public static class SlotTargetCalculator
{
    /// <returns>Mục tiêu từng khung, đúng thứ tự đầu vào; tổng luôn bằng <paramref name="shiftTarget"/>.</returns>
    public static IReadOnlyList<int> Calculate(int shiftTarget, IReadOnlyList<int> workingMinutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(shiftTarget);

        if (workingMinutes.Count == 0 || workingMinutes.Any(minutes => minutes <= 0))
        {
            throw new ArgumentException("Every slot needs working minutes.", nameof(workingMinutes));
        }

        var totalMinutes = workingMinutes.Sum(minutes => (long)minutes);
        var targets = workingMinutes
            .Select(minutes => (int)((long)shiftTarget * minutes / totalMinutes))
            .ToArray();

        // Làm tròn xuống nên phần thiếu luôn nhỏ hơn số khung: mỗi khung đầu nhận thêm 1.
        var remainder = shiftTarget - targets.Sum();

        for (var i = 0; i < remainder; i++)
        {
            targets[i]++;
        }

        return targets;
    }
}
