using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Claims;
using ShiftTally.Core.Users;

namespace ShiftTally.Web.Security;

/// <summary>Người đang đăng nhập. Nằm trong cookie đã mã hóa, trình duyệt không sửa được.</summary>
/// <param name="LineId">Line đã quét QR; null nếu đăng nhập bằng tên và mật khẩu.</param>
public sealed record UserSession(
    Guid UserId, Guid FactoryId, string Name, UserRole Role, int SessionVersion, Guid? LineId, string? LineName)
{
    private const string FactoryIdClaim = "factory_id";
    private const string SessionVersionClaim = "session_version";
    private const string LineIdClaim = "line_id";
    private const string LineNameClaim = "line_name";

    public ClaimsPrincipal ToPrincipal(string authenticationScheme)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, UserId.ToString()),
            new(FactoryIdClaim, FactoryId.ToString()),
            new(ClaimTypes.Name, Name),
            new(ClaimTypes.Role, Role.ToString()),
            new(SessionVersionClaim, SessionVersion.ToString(CultureInfo.InvariantCulture))
        };

        if (LineId is not null && LineName is not null)
        {
            claims.Add(new Claim(LineIdClaim, LineId.Value.ToString()));
            claims.Add(new Claim(LineNameClaim, LineName));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationScheme));
    }

    /// <returns>False nếu chưa đăng nhập hoặc cookie của phiên bản cũ thiếu thông tin.</returns>
    public static bool TryRead(ClaimsPrincipal? principal, [NotNullWhen(true)] out UserSession? session)
    {
        session = null;

        if (principal?.Identity?.IsAuthenticated is not true
            || !Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            || !Guid.TryParse(principal.FindFirstValue(FactoryIdClaim), out var factoryId)
            || !Enum.TryParse<UserRole>(principal.FindFirstValue(ClaimTypes.Role), out var role)
            || !int.TryParse(
                principal.FindFirstValue(SessionVersionClaim), CultureInfo.InvariantCulture, out var sessionVersion))
        {
            return false;
        }

        session = new UserSession(
            userId,
            factoryId,
            principal.FindFirstValue(ClaimTypes.Name) ?? "",
            role,
            sessionVersion,
            Guid.TryParse(principal.FindFirstValue(LineIdClaim), out var lineId) ? lineId : null,
            principal.FindFirstValue(LineNameClaim));
        return true;
    }
}
