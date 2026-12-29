namespace ShiftTally.Core;

/// <summary>Mã lỗi nghiệp vụ. Đã dùng thì không đổi tên, vì màn hình xử lý theo mã này.</summary>
public static class ErrorCodes
{
    public const string InvalidRequest = "INVALID_REQUEST";

    public const string TimeSlotsOverlap = "TIME_SLOTS_OVERLAP";
    public const string InvalidBreakMinutes = "INVALID_BREAK_MINUTES";

    public const string InvalidQuantity = "INVALID_QUANTITY";
    public const string SlowReasonRequired = "SLOW_REASON_REQUIRED";

    public const string EntryChanged = "ENTRY_CHANGED";
    public const string NothingChanged = "NOTHING_CHANGED";
    public const string CorrectionReasonRequired = "CORRECTION_REASON_REQUIRED";

    public const string EntryIdReused = "ENTRY_ID_REUSED";
    public const string InvalidDefectQuantity = "INVALID_DEFECT_QUANTITY";
    public const string VoidReasonRequired = "VOID_REASON_REQUIRED";
    public const string RepairExceedsDefects = "REPAIR_EXCEEDS_DEFECTS";
    public const string DefectVoided = "DEFECT_VOIDED";
    public const string DefectHasRepairs = "DEFECT_HAS_REPAIRS";
}
