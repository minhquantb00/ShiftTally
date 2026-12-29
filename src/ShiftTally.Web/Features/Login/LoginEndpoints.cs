using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using ShiftTally.Core;
using ShiftTally.Core.Users;
using ShiftTally.Web.Security;

namespace ShiftTally.Web.Features.Login;

public static class LoginEndpoints
{
    public static void MapLoginEndpoints(this IEndpointRouteBuilder routes)
    {
        // Chưa đăng nhập thì mới cần gọi các API này, nên phải cho phép người lạ.
        var anonymous = routes.MapGroup("/api")
            .AllowAnonymous()
            .RequireRateLimiting(SecurityExtensions.LoginRateLimit);

        anonymous.MapGet("/line-login/{qrToken}", GetLineScreenAsync);
        anonymous.MapPost("/line-login/{qrToken}", LogInAtLineAsync);
        anonymous.MapPost("/login", LogInByNameAsync);

        
        // Ép kiểu Delegate: hàm chỉ nhận HttpContext thì ASP.NET Core sẽ bỏ qua kết quả trả về.
        routes.MapPost("/api/logout", (Delegate)LogOutAsync);
        routes.MapGet("/api/session", GetSession);
    }

    private static async Task<IResult> GetLineScreenAsync(
        string qrToken, LoginService loginService, CancellationToken cancellationToken) =>
        await loginService.GetLineScreenAsync(qrToken, cancellationToken) is { } screen
            ? Results.Ok(screen)
            : ApiProblem.Create(ErrorCodes.QrNotValid);

    private static async Task<IResult> LogInAtLineAsync(
        string qrToken,
        LineLoginRequest request,
        LoginService loginService,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        if (!LoginPolicy.IsValidPin(request.Pin))
        {
            return ApiProblem.Create(ErrorCodes.InvalidRequest);
        }

        var outcome = await loginService.LogInAtLineAsync(qrToken, request.UserId, request.Pin!, cancellationToken);
        return await CompleteAsync(outcome, httpContext, "PIN chưa đúng");
    }

    private static async Task<IResult> LogInByNameAsync(
        LoginRequest request, LoginService loginService, HttpContext httpContext, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.LoginName) || string.IsNullOrEmpty(request.Password))
        {
            return ApiProblem.Create(ErrorCodes.InvalidRequest, "Nhập tên đăng nhập và mật khẩu");
        }

        var outcome = await loginService.LogInByNameAsync(request.LoginName, request.Password, cancellationToken);
        return await CompleteAsync(outcome, httpContext, "Tên đăng nhập hoặc mật khẩu chưa đúng");
    }

    private static async Task<IResult> CompleteAsync(
        LoginOutcome outcome, HttpContext httpContext, string wrongCredentialsTitle)
    {
        if (outcome.Session is not { } session)
        {
            return outcome.ErrorCode switch
            {
                ErrorCodes.WrongCredentials => ApiProblem.Create(ErrorCodes.WrongCredentials, wrongCredentialsTitle),
                ErrorCodes.AccountLocked => ApiProblem.Create(
                    ErrorCodes.AccountLocked, $"Nhập sai nhiều lần. Thử lại sau {outcome.LockedMinutes} phút."),
                _ => ApiProblem.Create(outcome.ErrorCode!)
            };
        }

        // IsPersistent: khóa màn hình hoặc đóng trình duyệt giữa ca thì không phải nhập lại PIN.
        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            session.ToPrincipal(CookieAuthenticationDefaults.AuthenticationScheme),
            new AuthenticationProperties { IsPersistent = true });

        return Results.Ok(ToResponse(session));
    }

    private static async Task<IResult> LogOutAsync(HttpContext httpContext)
    {
        await httpContext.SignOutAsync();
        return Results.NoContent();
    }

    private static IResult GetSession(HttpContext httpContext) =>
        UserSession.TryRead(httpContext.User, out var session)
            ? Results.Ok(ToResponse(session))
            : ApiProblem.Create(ErrorCodes.NotAuthenticated);

    private static SessionResponse ToResponse(UserSession session) => new(
        session.Name,
        session.Role.ToString(),
        session.LineName,
        RolePermissions.IsAllowed(session.Role, Permission.ManageFactory));
}
