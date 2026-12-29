using ShiftTally.Core;
using ShiftTally.Web.Security;

namespace ShiftTally.Web.Features.Login;

/// <summary>Đúng một trong hai: có phiên, hoặc có mã lỗi.</summary>
public sealed record LoginOutcome(UserSession? Session, string? ErrorCode, int LockedMinutes = 0)
{
    public static LoginOutcome Success(UserSession session) => new(session, null);

    public static LoginOutcome Failure(string errorCode) => new(null, errorCode);

    public static LoginOutcome Locked(TimeSpan remaining) =>
        new(null, ErrorCodes.AccountLocked, (int)Math.Ceiling(remaining.TotalMinutes));
}
