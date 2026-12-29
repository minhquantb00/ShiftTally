namespace ShiftTally.Core.Quality;

/// <summary>Mỗi sản phẩm chỉ đếm một lần, theo kết quả kiểm tra lần đầu (R13, R14, R15).</summary>
public static class QualityCalculator
{
    /// <summary>
    /// R13: hàng lỗi / (hàng đạt + hàng lỗi). Null khi khung chưa nhập hàng đạt hoặc tổng bằng 0.
    /// Hàng sửa xong không có trong công thức, vì không làm đổi kết quả lần đầu.
    /// </summary>
    public static decimal? CalculateDefectRate(int? goodQuantity, int defectQuantity)
    {
        if (goodQuantity is null)
        {
            return null;
        }

        var madeQuantity = (long)goodQuantity.Value + defectQuantity;
        return madeQuantity > 0 ? (decimal)defectQuantity / madeQuantity : null;
    }

    /// <summary>R15: tổng hàng đạt sau sửa.</summary>
    public static int CalculateFinalGoodQuantity(int goodQuantity, int repairedQuantity) =>
        checked(goodQuantity + repairedQuantity);
}
