using ShiftTally.Core.Output;
using ShiftTally.Core.Setup;

namespace ShiftTally.Core.Monitoring;

public static class SlotStatusRule
{
    /// <summary>
    /// R11: <paramref name="quantity"/> null là chưa nhập, 0 là đã nhập số 0; hai trường hợp khác nhau.
    /// </summary>
    public static SlotStatus Determine(
        int? quantity,
        int? target,
        int thresholdPercent,
        SlotPeriod period,
        DateTimeOffset now,
        TimeSpan gracePeriod)
    {
        if (quantity is not null)
        {
            if (target is not > 0)
            {
                return SlotStatus.Entered;
            }

            return SlowRule.RequiresSlowReason(quantity.Value, target, thresholdPercent)
                ? SlotStatus.Slow
                : SlotStatus.OnTarget;
        }

        if (now < period.StartsAt)
        {
            return SlotStatus.NotStarted;
        }

        return now <= period.EndsAt + gracePeriod ? SlotStatus.WaitingForEntry : SlotStatus.Missing;
    }
}
