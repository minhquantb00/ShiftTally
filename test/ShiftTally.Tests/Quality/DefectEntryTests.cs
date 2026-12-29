using ShiftTally.Core;
using ShiftTally.Core.Quality;

namespace ShiftTally.Tests.Quality;

public class DefectEntryTests
{
    private static readonly Guid Inspector = Guid.NewGuid();
    private static readonly DateTimeOffset Noon = new(2026, 12, 29, 5, 0, 0, TimeSpan.Zero);

    [Theory]
    [Trait("TC", "DD-07-TC06")]
    [InlineData(0)]
    [InlineData(-1)]
    public void R05_defect_quantity_below_one_is_rejected(int quantity)
    {
        Assert.Equal(ErrorCodes.InvalidDefectQuantity, CreateDefect(quantity).ErrorCode);
    }

    [Fact]
    [Trait("TC", "DD-07-TC10")]
    public void R15_repair_reduces_remaining_but_not_defect_quantity()
    {
        var defect = CreateDefect(6).Value;

        Assert.True(Repair(defect, 4).IsSuccess);

        Assert.Equal((6, 4, 2), (defect.Quantity, defect.RepairedQuantity, defect.RemainingQuantity));
    }

    [Fact]
    [Trait("TC", "DD-07-TC11")]
    public void R15_repair_above_remaining_is_rejected()
    {
        var defect = CreateDefect(6).Value;
        Repair(defect, 4);

        Assert.Equal(ErrorCodes.RepairExceedsDefects, Repair(defect, 3).ErrorCode);
        Assert.Equal(4, defect.RepairedQuantity);
        Assert.True(Repair(defect, 2).IsSuccess);
        Assert.Equal(0, defect.RemainingQuantity);
    }

    [Fact]
    [Trait("TC", "DD-07-TC13")]
    public void R10_repair_sent_twice_is_counted_once()
    {
        var defect = CreateDefect(6).Value;
        var repairId = Guid.NewGuid();

        Assert.True(Repair(defect, 6, repairId).IsSuccess);
        Assert.True(Repair(defect, 6, repairId).IsSuccess);

        Assert.Equal(6, defect.RepairedQuantity);
        Assert.Single(defect.Repairs);
        Assert.Equal(ErrorCodes.EntryIdReused, Repair(defect, 5, repairId).ErrorCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void R05_repair_quantity_below_one_is_rejected(int quantity)
    {
        Assert.Equal(ErrorCodes.InvalidDefectQuantity, Repair(CreateDefect(6).Value, quantity).ErrorCode);
    }

    [Fact]
    [Trait("TC", "DD-07-TC14")]
    public void Defect_with_repairs_cannot_be_voided_until_repairs_are_voided()
    {
        var defect = CreateDefect(6).Value;
        var repair = Repair(defect, 4).Value;

        Assert.Equal(ErrorCodes.DefectHasRepairs, defect.Void("Ghi nhầm", Inspector, Noon).ErrorCode);

        Assert.True(repair.Void("Bấm nhầm", Inspector, Noon).IsSuccess);
        Assert.Equal(6, defect.RemainingQuantity);
        Assert.True(defect.Void("Ghi nhầm", Inspector, Noon).IsSuccess);
    }

    [Fact]
    public void Voided_defect_cannot_be_repaired()
    {
        var defect = CreateDefect(6).Value;
        defect.Void("Ghi nhầm", Inspector, Noon);

        Assert.Equal(ErrorCodes.DefectVoided, Repair(defect, 1).ErrorCode);
    }

    [Fact]
    [Trait("TC", "DD-07-TC04")]
    public void Voiding_twice_keeps_first_record()
    {
        var defect = CreateDefect(6).Value;
        defect.Void("Ghi nhầm", Inspector, Noon);

        Assert.True(defect.Void("Lần hai", Guid.NewGuid(), Noon.AddHours(1)).IsSuccess);

        Assert.Equal(("Ghi nhầm", Inspector, Noon),
            (defect.Voided!.Reason, defect.Voided.VoidedBy, defect.Voided.VoidedAt));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void Void_without_reason_is_rejected(string? reason)
    {
        var defect = CreateDefect(6).Value;

        Assert.Equal(ErrorCodes.VoidReasonRequired, defect.Void(reason, Inspector, Noon).ErrorCode);
        Assert.Null(defect.Voided);
    }

    private static Result<DefectEntry> CreateDefect(int quantity) =>
        DefectEntry.Create(
            Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 12, 29), Guid.NewGuid(), Guid.NewGuid(),
            Guid.NewGuid(), quantity, Inspector, Noon);

    private static Result<DefectRepair> Repair(DefectEntry defect, int quantity, Guid? repairId = null) =>
        defect.RecordRepair(repairId ?? Guid.NewGuid(), quantity, Inspector, Noon);
}
