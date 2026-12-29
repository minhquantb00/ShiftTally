namespace ShiftTally.Core.Users;

public enum Permission
{
    /// <summary>Nhập và sửa sản lượng, lý do chậm.</summary>
    EnterOutput,

    /// <summary>Ghi hàng lỗi, hàng đã sửa đạt.</summary>
    RecordDefects,

    /// <summary>Theo dõi các line.</summary>
    MonitorLines,

    /// <summary>Xem báo cáo, xuất Excel.</summary>
    ViewReports,

    /// <summary>Danh mục, mục tiêu, người dùng.</summary>
    ManageFactory
}
