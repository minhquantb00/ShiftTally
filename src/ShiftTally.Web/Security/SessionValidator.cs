using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ShiftTally.Core.Users;
using ShiftTally.Data;

namespace ShiftTally.Web.Security;

/// <summary>
/// Kiểm tra lại phiên ở mỗi yêu cầu, để ngừng dùng một người hoặc đổi PIN có hiệu lực ngay.
/// </summary>
public static class SessionValidator
{
    public static async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        if (!UserSession.TryRead(context.Principal, out var session) || !await IsStillValidAsync(context, session))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();
        }
    }

    private static async Task<bool> IsStillValidAsync(CookieValidatePrincipalContext context, UserSession session)
    {
        var services = context.HttpContext.RequestServices;
        var cancellationToken = context.HttpContext.RequestAborted;

        // Từ đây, mọi truy vấn của yêu cầu này chỉ thấy dữ liệu của xưởng trong phiên.
        services.GetRequiredService<FactoryContext>().SetFactory(session.FactoryId);

        var dbContext = services.GetRequiredService<ShiftTallyDbContext>();
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        return await dbContext.Users.AnyAsync(
            user => user.Id == session.UserId
                && user.IsActive
                && user.SessionVersion == session.SessionVersion
                && (session.LineId == null || dbContext.Lines.Any(line => line.Id == session.LineId && line.IsActive))
                && (user.Role != UserRole.TeamLeader || dbContext.UserLines.Any(
                    userLine => userLine.UserId == user.Id && userLine.LineId == session.LineId)),
            cancellationToken);
    }
}
