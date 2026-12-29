namespace ShiftTally.Core.Users;

/// <summary>Bảng quyền trong document/01-business-overview/01-overview.md mục 4.</summary>
public static class RolePermissions
{
    public static bool IsAllowed(UserRole role, Permission permission) => role switch
    {
        UserRole.TeamLeader => permission is Permission.EnterOutput or Permission.MonitorLines,
        UserRole.QualityController => permission is Permission.RecordDefects or Permission.MonitorLines,
        UserRole.Supervisor => permission is not Permission.ManageFactory,
        UserRole.FactoryManager => true,
        _ => false
    };

    /// <summary>Tổ trưởng chỉ dùng được line đã quét QR; các vai trò khác dùng được mọi line trong xưởng.</summary>
    public static bool CanUseLine(UserRole role, Guid? sessionLineId, Guid lineId) =>
        role is not UserRole.TeamLeader || sessionLineId == lineId;

    /// <summary>Tổ trưởng và QC đăng nhập bằng QR và PIN; quản đốc và quản lý dùng tên đăng nhập.</summary>
    public static bool UsesPin(UserRole role) => role is UserRole.TeamLeader or UserRole.QualityController;
}
