namespace ShiftTally.Core.Monitoring;

public enum SlotStatus
{
    /// <summary>Đã nhập, không có mục tiêu để so.</summary>
    Entered,

    /// <summary>Đã nhập, dưới ngưỡng.</summary>
    Slow,

    /// <summary>Đã nhập, đạt ngưỡng.</summary>
    OnTarget,

    /// <summary>Chưa tới giờ.</summary>
    NotStarted,

    /// <summary>Chờ nhập.</summary>
    WaitingForEntry,

    /// <summary>Chưa nhập dù đã quá giờ.</summary>
    Missing
}
