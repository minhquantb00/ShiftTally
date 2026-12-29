namespace ShiftTally.Core.Users;

public static class LoginPolicy
{
    public const int PinLength = 6;
    public const int MaxFailedAttempts = 5;

    public static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(5);

    public static readonly TimeSpan SessionDuration = TimeSpan.FromHours(12);

    public static bool IsValidPin(string? pin) => pin?.Length == PinLength && pin.All(char.IsAsciiDigit);
}
