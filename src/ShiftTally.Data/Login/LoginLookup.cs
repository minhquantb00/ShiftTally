using Microsoft.EntityFrameworkCore;

namespace ShiftTally.Data.Login;

/// <summary>
/// Tra xưởng trước khi đăng nhập. Đây là hai chỗ duy nhất được nhìn qua ranh giới xưởng,
/// và chỉ trả về mã định danh.
/// </summary>
public static class LoginLookup
{
    /// <returns>Null nếu mã QR không có hoặc line đã ngừng dùng.</returns>
    public static Task<LineLocation?> FindLineByQrAsync(
        this ShiftTallyDbContext dbContext, string qrToken, CancellationToken cancellationToken) =>
        dbContext.Database
            .SqlQuery<LineLocation>(
                $"""select factory_id as "FactoryId", line_id as "LineId" from resolve_line_by_qr({qrToken})""")
            .SingleOrDefaultAsync(cancellationToken);

    /// <param name="loginName">Tên đã chuẩn hóa bằng User.NormalizeLoginName.</param>
    public static Task<UserLocation?> FindUserByLoginAsync(
        this ShiftTallyDbContext dbContext, string loginName, CancellationToken cancellationToken) =>
        dbContext.Database
            .SqlQuery<UserLocation>(
                $"""select factory_id as "FactoryId", user_id as "UserId" from resolve_user_by_login({loginName})""")
            .SingleOrDefaultAsync(cancellationToken);
}
