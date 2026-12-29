using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using ShiftTally.Core;
using ShiftTally.Core.Users;

namespace ShiftTally.Web.Security;

public static class SecurityExtensions
{
    public const string LoginRateLimit = "login";

    // Cả xưởng thường ra Internet bằng một địa chỉ IP, nên ngưỡng phải đủ cho lúc đổi ca.
    private const int LoginRequestsPerMinute = 200;

    public static void AddShiftTallySecurity(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<SecretHasher>();

        builder.Services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "shifttally_session";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                    ? CookieSecurePolicy.SameAsRequest
                    : CookieSecurePolicy.Always;
                options.ExpireTimeSpan = LoginPolicy.SessionDuration;
                options.SlidingExpiration = false;
                options.LoginPath = "/login";
                options.Events.OnValidatePrincipal = SessionValidator.ValidateAsync;
                options.Events.OnRedirectToLogin = context => RespondAsync(context, ErrorCodes.NotAuthenticated);
                options.Events.OnRedirectToAccessDenied = context => RespondAsync(context, ErrorCodes.NotAllowed);
            });

        var authorization = builder.Services.AddAuthorizationBuilder()
            // Quên khai báo quyền thì API mới vẫn bị khóa, không bị mở cho mọi người.
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        foreach (var permission in Enum.GetValues<Permission>())
        {
            authorization.AddPolicy(permission.ToString(), policy => policy.RequireAssertion(
                context => UserSession.TryRead(context.User, out var session)
                    && RolePermissions.IsAllowed(session.Role, permission)));
        }

        builder.Services.AddRateLimiter(options =>
        {
            options.OnRejected = async (context, _) =>
                await ApiProblem.Create(ErrorCodes.TooManyRequests).ExecuteAsync(context.HttpContext);
            options.AddPolicy(LoginRateLimit, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = LoginRequestsPerMinute,
                    Window = TimeSpan.FromMinutes(1)
                }));
        });
    }

    public static TBuilder RequirePermission<TBuilder>(this TBuilder builder, Permission permission)
        where TBuilder : IEndpointConventionBuilder =>
        builder.RequireAuthorization(permission.ToString());

    private static Task RespondAsync(RedirectContext<CookieAuthenticationOptions> context, string errorCode)
    {
        if (!context.Request.Path.StartsWithSegments("/api") && errorCode == ErrorCodes.NotAuthenticated)
        {
            context.Response.Redirect("/login");
            return Task.CompletedTask;
        }

        return ApiProblem.Create(errorCode).ExecuteAsync(context.HttpContext);
    }
}
