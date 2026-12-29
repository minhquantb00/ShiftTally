using ShiftTally.Core.Planning;

namespace ShiftTally.Tests.Planning;

public class SlotTargetCalculatorTests
{
    [Fact]
    [Trait("TC", "DD-03-TC01")]
    public void Equal_slots_get_equal_targets()
    {
        Assert.Equal(new[] { 150, 150, 150, 150 }, SlotTargetCalculator.Calculate(600, [120, 120, 120, 120]));
    }

    [Fact]
    [Trait("TC", "DD-03-TC02")]
    public void Shorter_slot_gets_smaller_target()
    {
        Assert.Equal(new[] { 261, 261, 261, 217 }, SlotTargetCalculator.Calculate(1000, [120, 120, 120, 100]));
    }

    [Fact]
    [Trait("TC", "DD-03-TC03")]
    public void Remainder_goes_to_first_slots()
    {
        Assert.Equal(new[] { 1, 1, 1, 0 }, SlotTargetCalculator.Calculate(3, [120, 120, 120, 120]));
    }

    [Fact]
    [Trait("TC", "DD-03-TC04")]
    public void Sum_always_equals_shift_target()
    {
        // Hạt giống cố định để lần chạy nào cũng giống nhau.
        var random = new Random(20261229);

        for (var run = 0; run < 2000; run++)
        {
            var minutes = Enumerable.Range(0, random.Next(1, 13)).Select(_ => random.Next(1, 481)).ToArray();
            var target = random.Next(0, 100_000);

            var targets = SlotTargetCalculator.Calculate(target, minutes);

            Assert.Equal(target, targets.Sum());
            Assert.True(targets.All(value => value >= 0));
        }
    }

    [Fact]
    public void Very_large_target_does_not_overflow()
    {
        Assert.Equal(int.MaxValue, SlotTargetCalculator.Calculate(int.MaxValue, [480, 480, 480]).Sum(value => (long)value));
    }

    [Fact]
    public void Slot_without_working_minutes_is_a_programming_error()
    {
        Assert.Throws<ArgumentException>(() => SlotTargetCalculator.Calculate(100, [120, 0]));
        Assert.Throws<ArgumentException>(() => SlotTargetCalculator.Calculate(100, []));
    }
}
