using ShiftTally.Core.Quality;

namespace ShiftTally.Tests.Quality;

public class QualityCalculatorTests
{
    [Fact]
    [Trait("TC", "DD-07-TC07")]
    public void R13_defect_rate_uses_good_plus_defect()
    {
        Assert.Equal(6m / 124m, QualityCalculator.CalculateDefectRate(118, 6));
    }

    [Theory]
    [Trait("TC", "DD-07-TC08")]
    [Trait("TC", "DD-07-TC09")]
    [InlineData(0, 0)]
    [InlineData(null, 3)]
    public void R13_no_rate_without_production(int? goodQuantity, int defectQuantity)
    {
        Assert.Null(QualityCalculator.CalculateDefectRate(goodQuantity, defectQuantity));
    }

    [Theory]
    [InlineData(118, 0, 0)]
    [InlineData(0, 5, 1)]
    public void R13_rate_at_limits(int goodQuantity, int defectQuantity, int expected)
    {
        Assert.Equal((decimal)expected, QualityCalculator.CalculateDefectRate(goodQuantity, defectQuantity));
    }

    [Fact]
    public void R15_final_good_adds_repaired()
    {
        Assert.Equal(122, QualityCalculator.CalculateFinalGoodQuantity(118, 4));
    }
}
