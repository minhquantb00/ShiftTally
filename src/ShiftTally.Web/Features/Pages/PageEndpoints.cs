using ShiftTally.Core.Users;
using ShiftTally.Web.Security;

namespace ShiftTally.Web.Features.Pages;

/// <summary>Các trang HTML. Trang nằm trong chương trình, không nằm trong wwwroot, để kiểm tra được quyền.</summary>
public static class PageEndpoints
{
    public static void MapPageEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/", () => Page("home.html"));
        routes.MapGet("/admin", () => Page("admin.html")).RequirePermission(Permission.ManageFactory);

        // Hai trang đăng nhập phải mở được khi chưa đăng nhập.
        routes.MapGet("/login", () => Page("login.html")).AllowAnonymous();
        routes.MapGet("/l/{qrToken}", (string qrToken) => Page("line-login.html")).AllowAnonymous();
    }

    private static IResult Page(string fileName) => Results.Stream(
        typeof(PageEndpoints).Assembly.GetManifestResourceStream(fileName)
            ?? throw new InvalidOperationException($"Missing page {fileName}."),
        "text/html; charset=utf-8");
}
