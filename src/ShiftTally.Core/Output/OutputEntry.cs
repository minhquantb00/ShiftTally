namespace ShiftTally.Core.Output;

/// <summary>Số hàng đạt của một line trong một khung ghi (R04).</summary>
public sealed class OutputEntry
{
    private const int MinCorrectionReasonLength = 3;

    private OutputEntry()
    {
    }

    /// <summary>Do thiết bị tạo, để gửi lại không sinh dòng mới (R10).</summary>
    public Guid Id { get; private init; }

    public Guid LineId { get; private init; }

    public DateOnly ProductionDate { get; private init; }

    public Guid TimeSlotId { get; private init; }

    public Guid ProductId { get; private init; }

    public int Quantity { get; private set; }

    /// <summary>Mục tiêu lúc lưu. Đổi kế hoạch sau này không làm đổi giá trị này.</summary>
    public int? TargetQuantity { get; private init; }

    /// <summary>Ngưỡng chậm lúc lưu.</summary>
    public int ThresholdPercent { get; private init; }

    public Guid? SlowReasonId { get; private set; }

    public Guid EnteredBy { get; private init; }

    public DateTimeOffset EnteredAt { get; private init; }

    /// <summary>Tăng mỗi lần sửa, để phát hiện hai người sửa cùng lúc.</summary>
    public int Version { get; private set; } = 1;

    public static Result<OutputEntry> Create(
        Guid id,
        Guid lineId,
        DateOnly productionDate,
        Guid timeSlotId,
        Guid productId,
        int quantity,
        int? targetQuantity,
        int thresholdPercent,
        Guid? slowReasonId,
        Guid enteredBy,
        DateTimeOffset enteredAt)
    {
        // Hai giá trị này do máy chủ đọc từ cài đặt; sai nghĩa là lỗi lập trình.
        ArgumentOutOfRangeException.ThrowIfNegative(targetQuantity ?? 0, nameof(targetQuantity));
        ArgumentOutOfRangeException.ThrowIfLessThan(thresholdPercent, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(thresholdPercent, 100);

        var checkedReason = CheckQuantity(quantity, targetQuantity, thresholdPercent, slowReasonId);

        if (!checkedReason.IsSuccess)
        {
            return Result<OutputEntry>.Failure(checkedReason.ErrorCode!);
        }

        return new OutputEntry
        {
            Id = id,
            LineId = lineId,
            ProductionDate = productionDate,
            TimeSlotId = timeSlotId,
            ProductId = productId,
            Quantity = quantity,
            TargetQuantity = targetQuantity,
            ThresholdPercent = thresholdPercent,
            SlowReasonId = checkedReason.Value,
            EnteredBy = enteredBy,
            EnteredAt = enteredAt
        };
    }

    /// <summary>R09: đổi số và trả về bản ghi lịch sử để lưu cùng lúc.</summary>
    public Result<OutputCorrection> Correct(
        Guid correctionId,
        int expectedVersion,
        int newQuantity,
        Guid? slowReasonId,
        string? correctionReason,
        Guid correctedBy,
        DateTimeOffset correctedAt)
    {
        if (expectedVersion != Version)
        {
            return Result<OutputCorrection>.Failure(ErrorCodes.EntryChanged);
        }

        var checkedReason = CheckQuantity(newQuantity, TargetQuantity, ThresholdPercent, slowReasonId);

        if (!checkedReason.IsSuccess)
        {
            return Result<OutputCorrection>.Failure(checkedReason.ErrorCode!);
        }

        if (newQuantity == Quantity && checkedReason.Value == SlowReasonId)
        {
            return Result<OutputCorrection>.Failure(ErrorCodes.NothingChanged);
        }

        var trimmedReason = correctionReason?.Trim() ?? "";

        if (trimmedReason.Length < MinCorrectionReasonLength)
        {
            return Result<OutputCorrection>.Failure(ErrorCodes.CorrectionReasonRequired);
        }

        var correction = new OutputCorrection(
            correctionId, Id, Quantity, newQuantity, SlowReasonId, checkedReason.Value,
            trimmedReason, correctedBy, correctedAt);

        Quantity = newQuantity;
        SlowReasonId = checkedReason.Value;
        Version++;

        return correction;
    }

    /// <summary>R05 và R07. Trả về lý do chậm được giữ lại: null khi khung không chậm.</summary>
    private static Result<Guid?> CheckQuantity(
        int quantity, int? targetQuantity, int thresholdPercent, Guid? slowReasonId)
    {
        if (quantity < 0)
        {
            return Result<Guid?>.Failure(ErrorCodes.InvalidQuantity);
        }

        if (!SlowRule.RequiresSlowReason(quantity, targetQuantity, thresholdPercent))
        {
            return (Guid?)null;
        }

        return slowReasonId is null
            ? Result<Guid?>.Failure(ErrorCodes.SlowReasonRequired)
            : slowReasonId;
    }
}
