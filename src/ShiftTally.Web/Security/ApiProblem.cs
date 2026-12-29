using ShiftTally.Core;

namespace ShiftTally.Web.Security;

/// <summary>Đổi mã lỗi thành câu trả lời HTTP. Màn hình xử lý theo code, không theo câu chữ.</summary>
public static class ApiProblem
{
    public const string CodeExtension = "code";

    /// <param name="title">Câu thay cho câu mặc định, khi cần thêm chi tiết.</param>
    public static IResult Create(string code, string? title = null)
    {
        var (status, defaultTitle) = Describe(code);

        return Results.Problem(
            statusCode: status,
            title: title ?? defaultTitle,
            extensions: new Dictionary<string, object?> { [CodeExtension] = code });
    }

    /// <summary>Mã lỗi cho câu trả lời do ASP.NET Core tự tạo.</summary>
    public static string GetDefaultCode(int? status) => status switch
    {
        StatusCodes.Status401Unauthorized => ErrorCodes.NotAuthenticated,
        StatusCodes.Status403Forbidden => ErrorCodes.NotAllowed,
        StatusCodes.Status404NotFound => ErrorCodes.NotFound,
        >= 400 and < 500 => ErrorCodes.InvalidRequest,
        _ => ErrorCodes.UnexpectedError
    };

    private static (int Status, string Title) Describe(string code) => code switch
    {
        ErrorCodes.InvalidRequest => (StatusCodes.Status400BadRequest, "Dữ liệu gửi lên chưa đúng"),
        ErrorCodes.NotAuthenticated => (StatusCodes.Status401Unauthorized, "Bạn cần đăng nhập"),
        ErrorCodes.NotAllowed => (StatusCodes.Status403Forbidden, "Bạn không có quyền làm việc này"),
        ErrorCodes.NotFound => (StatusCodes.Status404NotFound, "Không tìm thấy"),
        ErrorCodes.TooManyRequests =>
            (StatusCodes.Status429TooManyRequests, "Có quá nhiều lượt đăng nhập. Đợi một phút rồi thử lại."),
        ErrorCodes.QrNotValid =>
            (StatusCodes.Status404NotFound, "Mã QR không còn dùng. Báo quản lý xưởng."),
        ErrorCodes.WrongCredentials =>
            (StatusCodes.Status401Unauthorized, "Thông tin đăng nhập chưa đúng"),
        ErrorCodes.AccountLocked => (StatusCodes.Status423Locked, "Nhập sai nhiều lần. Thử lại sau ít phút."),
        _ => throw new ArgumentOutOfRangeException(nameof(code), code, "Error code has no HTTP response.")
    };
}
