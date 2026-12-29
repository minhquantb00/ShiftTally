namespace ShiftTally.Core.Output;

/// <summary>So hàng đạt với mục tiêu của khung (R06, R07).</summary>
public static class SlowRule
{
    /// <summary>Tỷ lệ đạt, ví dụ 0,786667. Null khi không có mục tiêu (R06).</summary>
    public static decimal? CalculateAchievementRate(int quantity, int? target) =>
        target is > 0 ? (decimal)quantity / target.Value : null;

    // R07: dưới ngưỡng thì cần lý do; bằng ngưỡng thì không. Nhân số nguyên để không sai do làm tròn.
    public static bool RequiresSlowReason(int quantity, int? target, int thresholdPercent) =>
        target is > 0 && (long)quantity * 100 < (long)target.Value * thresholdPercent;
}
