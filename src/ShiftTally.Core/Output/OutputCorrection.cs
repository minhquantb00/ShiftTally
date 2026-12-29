namespace ShiftTally.Core.Output;

/// <summary>Một lần sửa số. Chỉ thêm, không sửa, không xóa (R09).</summary>
public sealed record OutputCorrection(
    Guid Id,
    Guid OutputEntryId,
    int OldQuantity,
    int NewQuantity,
    Guid? OldSlowReasonId,
    Guid? NewSlowReasonId,
    string CorrectionReason,
    Guid CorrectedBy,
    DateTimeOffset CorrectedAt);
