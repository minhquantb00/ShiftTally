namespace ShiftTally.Core.Users;

public sealed class User : FactoryEntity
{
    private User()
    {
    }

    /// <param name="loginName">Bắt buộc với quản đốc và quản lý; phải để null với tổ trưởng và QC.</param>
    /// <param name="secretHash">PIN hoặc mật khẩu đã băm.</param>
    public User(Guid factoryId, string name, UserRole role, string? loginName, string secretHash)
        : base(factoryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(secretHash);

        if (RolePermissions.UsesPin(role) != string.IsNullOrWhiteSpace(loginName))
        {
            throw new ArgumentException("Only supervisors and managers have a login name.", nameof(loginName));
        }

        Name = name.Trim();
        Role = role;
        LoginName = loginName is null ? null : NormalizeLoginName(loginName);
        SecretHash = secretHash;
    }

    public string Name { get; private set; } = "";

    public UserRole Role { get; private set; }

    public string? LoginName { get; private set; }

    public string SecretHash { get; private set; } = "";

    public int FailedAttempts { get; private set; }

    public DateTimeOffset? LockedUntil { get; private set; }

    /// <summary>Tăng khi đổi PIN, mật khẩu hoặc vai trò, để các phiên cũ hết hiệu lực.</summary>
    public int SessionVersion { get; private set; } = 1;

    public bool IsActive { get; private set; } = true;

    public static string NormalizeLoginName(string loginName) => loginName.Trim().ToLowerInvariant();

    public bool IsLocked(DateTimeOffset now) => LockedUntil > now;

    public void RecordFailedLogin(DateTimeOffset now)
    {
        FailedAttempts++;

        if (FailedAttempts >= LoginPolicy.MaxFailedAttempts)
        {
            // Đếm lại từ đầu, để hết hạn khóa thì lại có đủ số lần thử.
            FailedAttempts = 0;
            LockedUntil = now + LoginPolicy.LockDuration;
        }
    }

    public void RecordSuccessfulLogin()
    {
        FailedAttempts = 0;
        LockedUntil = null;
    }
}
