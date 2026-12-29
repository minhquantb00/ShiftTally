namespace ShiftTally.Core.Setup;

/// <summary>Khoảng thời gian thật; tính cả <see cref="StartsAt"/>, không tính <see cref="EndsAt"/>.</summary>
public readonly record struct SlotPeriod(DateTimeOffset StartsAt, DateTimeOffset EndsAt);
