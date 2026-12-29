using ShiftTally.Core;

namespace ShiftTally.Web.Security;

/// <summary>
/// Chống CSRF: trang web khác không thể dùng cookie của người dùng để làm thay đổi dữ liệu.
/// </summary>
public static class CrossSiteRequestGuard
{
    public static async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (IsSafeMethod(context.Request.Method) || IsSameSite(context.Request))
        {
            await next(context);
            return;
        }

        await ApiProblem.Create(ErrorCodes.NotAllowed).ExecuteAsync(context);
    }

    private static bool IsSafeMethod(string method) =>
        HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);

    private static bool IsSameSite(HttpRequest request)
    {
        // Trình duyệt tự gửi header này, trang web không giả được. Chỉ có khi dùng HTTPS hoặc localhost.
        var fetchSite = request.Headers["Sec-Fetch-Site"].ToString();

        if (fetchSite.Length > 0)
        {
            return fetchSite is "same-origin" or "none";
        }

        // Không có Origin nghĩa là không phải trình duyệt gọi, nên không có cookie để lợi dụng.
        var origin = request.Headers.Origin.ToString();
        return origin.Length == 0
            || (Uri.TryCreate(origin, UriKind.Absolute, out var uri) && uri.Authority == request.Host.Value);
    }
}
