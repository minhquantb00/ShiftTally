using ShiftTally.Core.Output;

namespace ShiftTally.Tests.Output;

public class SlowRuleTests
{
    [Theory]
    [InlineData(169, 200, 85, true)]
    [InlineData(170, 200, 85, false)]
    [InlineData(171, 200, 85, false)]
    [InlineData(118, 150, 85, true)]
    [InlineData(127, 150, 85, true)]
    [InlineData(128, 150, 85, false)]
    [InlineData(0, 150, 85, true)]
    [InlineData(99, 100, 100, true)]
    [InlineData(100, 100, 100, false)]
    public void R07_reason_is_required_only_below_threshold(
        int quantity, int target, int thresholdPercent, bool expected)
    {
        Assert.Equal(expected, SlowRule.RequiresSlowReason(quantity, target, thresholdPercent));
    }

    [Fact]
    public void R07_compares_before_rounding()
    {
        // 84,96% hiển thị thành 85,0% nhưng vẫn dưới ngưỡng.
        Assert.True(SlowRule.RequiresSlowReason(8496, 10_000, 85));
    }

    [Fact]
    public void R07_very_large_numbers_do_not_overflow()
    {
        Assert.False(SlowRule.RequiresSlowReason(int.MaxValue, int.MaxValue, 85));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    public void R06_no_target_means_no_rate_and_no_reason(int? target)
    {
        Assert.Null(SlowRule.CalculateAchievementRate(50, target));
        Assert.False(SlowRule.RequiresSlowReason(0, target, 85));
    }

    [Fact]
    public void R06_rate_is_quantity_divided_by_target()
    {
        Assert.Equal(0.787m, Math.Round(SlowRule.CalculateAchievementRate(118, 150)!.Value, 3));
        Assert.Equal(1.013m, Math.Round(SlowRule.CalculateAchievementRate(152, 150)!.Value, 3));
    }
}
