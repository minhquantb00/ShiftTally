using ShiftTally.Core;
using ShiftTally.Core.Output;

namespace ShiftTally.Tests.Output;

public class OutputEntryTests
{
    private static readonly Guid WaitingForMaterial = Guid.NewGuid();
    private static readonly Guid MachineBroken = Guid.NewGuid();
    private static readonly Guid Supervisor = Guid.NewGuid();
    private static readonly DateTimeOffset Noon = new(2026, 12, 29, 5, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("TC", "DD-04-TC01")]
    public void R07_on_target_needs_no_reason()
    {
        Assert.True(CreateEntry(152, target: 150).IsSuccess);
    }

    [Fact]
    [Trait("TC", "DD-04-TC02")]
    public void R07_slow_without_reason_is_rejected()
    {
        Assert.Equal(ErrorCodes.SlowReasonRequired, CreateEntry(118, target: 150).ErrorCode);
    }

    [Theory]
    [Trait("TC", "DD-04-TC03")]
    [Trait("TC", "DD-04-TC04")]
    [InlineData(170, null)]
    [InlineData(169, ErrorCodes.SlowReasonRequired)]
    public void R07_boundary_is_85_percent(int quantity, string? expectedError)
    {
        Assert.Equal(expectedError, CreateEntry(quantity, target: 200).ErrorCode);
    }

    [Theory]
    [Trait("TC", "DD-04-TC05")]
    [InlineData(null)]
    [InlineData(0)]
    public void R06_no_target_needs_no_reason(int? target)
    {
        Assert.True(CreateEntry(10, target).IsSuccess);
    }

    [Fact]
    [Trait("TC", "DD-04-TC12")]
    public void R05_negative_quantity_is_rejected()
    {
        Assert.Equal(ErrorCodes.InvalidQuantity, CreateEntry(-1, target: 150).ErrorCode);
    }

    [Fact]
    public void R05_zero_is_accepted_with_reason()
    {
        Assert.Equal(0, CreateEntry(0, target: 150, MachineBroken).Value.Quantity);
    }

    [Fact]
    public void Reason_is_dropped_when_slot_is_not_slow()
    {
        Assert.Null(CreateEntry(150, target: 150, MachineBroken).Value.SlowReasonId);
    }

    [Fact]
    [Trait("TC", "DD-05-TC01")]
    public void R09_correction_keeps_old_value_and_drops_reason_when_on_target()
    {
        var entry = CreateEntry(118, target: 150, WaitingForMaterial).Value;

        var correction = Correct(entry, 128).Value;

        Assert.Equal(128, entry.Quantity);
        Assert.Null(entry.SlowReasonId);
        Assert.Equal(2, entry.Version);
        Assert.Equal(entry.Id, correction.OutputEntryId);
        Assert.Equal((118, 128), (correction.OldQuantity, correction.NewQuantity));
        Assert.Equal(WaitingForMaterial, correction.OldSlowReasonId);
        Assert.Null(correction.NewSlowReasonId);
        Assert.Equal("Đếm thiếu một khay", correction.CorrectionReason);
        Assert.Equal(Supervisor, correction.CorrectedBy);
        Assert.Equal(Noon, correction.CorrectedAt);
    }

    [Fact]
    [Trait("TC", "DD-05-TC02")]
    public void R07_correction_to_slow_value_needs_reason()
    {
        var entry = CreateEntry(152, target: 150).Value;

        Assert.Equal(ErrorCodes.SlowReasonRequired, Correct(entry, 100).ErrorCode);
        Assert.Equal(152, entry.Quantity);
        Assert.Equal(1, entry.Version);
    }

    [Fact]
    [Trait("TC", "DD-05-TC03")]
    public void Correction_based_on_old_version_is_rejected()
    {
        var entry = CreateEntry(150, target: 150).Value;
        Assert.True(Correct(entry, 151, expectedVersion: 1).IsSuccess);

        Assert.Equal(ErrorCodes.EntryChanged, Correct(entry, 149, expectedVersion: 1).ErrorCode);
        Assert.Equal(151, entry.Quantity);
    }

    [Fact]
    [Trait("TC", "DD-05-TC07")]
    public void R09_history_links_old_and_new_values()
    {
        var entry = CreateEntry(150, target: 150).Value;

        var history = new[] { 151, 149, 155 }
            .Select(quantity => Correct(entry, quantity, expectedVersion: entry.Version).Value)
            .Select(correction => (correction.OldQuantity, correction.NewQuantity))
            .ToArray();

        Assert.Equal(new[] { (150, 151), (151, 149), (149, 155) }, history);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ab  ")]
    public void R09_correction_without_reason_is_rejected(string? reason)
    {
        var entry = CreateEntry(150, target: 150).Value;

        Assert.Equal(ErrorCodes.CorrectionReasonRequired, Correct(entry, 151, reason: reason).ErrorCode);
        Assert.Equal(150, entry.Quantity);
    }

    [Fact]
    public void Correction_with_same_value_is_rejected()
    {
        var entry = CreateEntry(118, target: 150, WaitingForMaterial).Value;

        Assert.Equal(ErrorCodes.NothingChanged, Correct(entry, 118, WaitingForMaterial).ErrorCode);
    }

    [Fact]
    public void Correction_can_change_only_the_slow_reason()
    {
        var entry = CreateEntry(118, target: 150, WaitingForMaterial).Value;

        Assert.True(Correct(entry, 118, MachineBroken).IsSuccess);
        Assert.Equal(MachineBroken, entry.SlowReasonId);
    }

    [Fact]
    public void R05_correction_to_negative_is_rejected()
    {
        Assert.Equal(ErrorCodes.InvalidQuantity, Correct(CreateEntry(150, target: 150).Value, -1).ErrorCode);
    }

    private static Result<OutputEntry> CreateEntry(int quantity, int? target, Guid? slowReasonId = null) =>
        OutputEntry.Create(
            Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 12, 29), Guid.NewGuid(), Guid.NewGuid(),
            quantity, target, thresholdPercent: 85, slowReasonId, Guid.NewGuid(), Noon);

    private static Result<OutputCorrection> Correct(
        OutputEntry entry, int quantity, Guid? slowReasonId = null, int expectedVersion = 1,
        string? reason = " Đếm thiếu một khay ") =>
        entry.Correct(Guid.NewGuid(), expectedVersion, quantity, slowReasonId, reason, Supervisor, Noon);
}
