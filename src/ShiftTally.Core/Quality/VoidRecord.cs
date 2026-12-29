namespace ShiftTally.Core.Quality;

/// <summary>Ai hủy, lúc nào, vì sao. Bản ghi bị hủy vẫn được giữ lại.</summary>
public sealed record VoidRecord
{
    private VoidRecord(string reason, Guid voidedBy, DateTimeOffset voidedAt)
    {
        Reason = reason;
        VoidedBy = voidedBy;
        VoidedAt = voidedAt;
    }

    public string Reason { get; }

    public Guid VoidedBy { get; }

    public DateTimeOffset VoidedAt { get; }

    internal static Result<VoidRecord> Create(string? reason, Guid voidedBy, DateTimeOffset voidedAt) =>
        string.IsNullOrWhiteSpace(reason)
            ? Result<VoidRecord>.Failure(ErrorCodes.VoidReasonRequired)
            : new VoidRecord(reason.Trim(), voidedBy, voidedAt);
}
