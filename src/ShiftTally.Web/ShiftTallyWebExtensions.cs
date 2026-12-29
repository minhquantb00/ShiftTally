using ShiftTally.Data;
using ShiftTally.Web.Features.Login;
using ShiftTally.Web.Features.Pages;
using ShiftTally.Web.Security;

namespace ShiftTally.Web;

/// <summary>Cấu hình máy chủ. Kiểm thử dùng lại đúng phần này, nên chạy giống phần mềm thật.</summary>
public static class ShiftTallyWebExtensions
{
    private const long MaxRequestBytes = 64 * 1024;

    public static void AddShiftTally(this WebApplicationBuilder builder, string connectionString)
    {
        builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = MaxRequestBytes);
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddShiftTallyData(connectionString);
        builder.Services.AddSingleton<LoginService>();
        builder.AddShiftTallySecurity();

        // Dữ liệu sai định dạng thì trả lỗi 400, không ném exception.
        builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
        builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            context.ProblemDetails.Extensions.TryAdd(
                ApiProblem.CodeExtension, ApiProblem.GetDefaultCode(context.ProblemDetails.Status)));
    }

    public static void UseShiftTally(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.Use(AddSecurityHeaders);
        app.UseStaticFiles();
        app.Use(CrossSiteRequestGuard.InvokeAsync);
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapPageEndpoints();
        app.MapLoginEndpoints();
    }

    private static Task AddSecurityHeaders(HttpContext context, RequestDelegate next)
    {
        var headers = context.Response.Headers;
        headers.ContentSecurityPolicy =
            "default-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'self'";
        headers.XContentTypeOptions = "nosniff";

        // Địa chỉ trang đăng nhập có chứa mã QR của line, nên không gửi sang trang web khác.
        headers["Referrer-Policy"] = "no-referrer";
        return next(context);
    }
}
