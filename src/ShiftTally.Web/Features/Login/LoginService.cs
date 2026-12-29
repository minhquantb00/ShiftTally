using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ShiftTally.Core;
using ShiftTally.Core.Users;
using ShiftTally.Data;
using ShiftTally.Data.Login;
using ShiftTally.Web.Security;

namespace ShiftTally.Web.Features.Login;

/// <summary>
/// Mỗi lần đăng nhập dùng một DbContext riêng: người đang có phiên ở xưởng A vẫn quét được QR của xưởng B.
/// </summary>
public sealed class LoginService(
    IServiceScopeFactory scopeFactory, SecretHasher secretHasher, TimeProvider timeProvider)
{
    public async Task<LineLoginScreenResponse?> GetLineScreenAsync(string qrToken, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ShiftTallyDbContext>();

        if (await dbContext.FindLineByQrAsync(qrToken, cancellationToken) is not { } location)
        {
            return null;
        }

        scope.ServiceProvider.GetRequiredService<FactoryContext>().SetFactory(location.FactoryId);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var lineName = await GetLineNameAsync(dbContext, location.LineId, cancellationToken);
        var users = await dbContext.Users
            .AsNoTracking()
            .Where(CanLogInAtLine(dbContext, location.LineId))
            .OrderBy(user => user.Name)
            .Select(user => new LineUserResponse(user.Id, user.Name))
            .ToListAsync(cancellationToken);

        return new LineLoginScreenResponse(lineName, users);
    }

    public async Task<LoginOutcome> LogInAtLineAsync(
        string qrToken, Guid userId, string pin, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ShiftTallyDbContext>();

        if (await dbContext.FindLineByQrAsync(qrToken, cancellationToken) is not { } location)
        {
            return LoginOutcome.Failure(ErrorCodes.QrNotValid);
        }

        scope.ServiceProvider.GetRequiredService<FactoryContext>().SetFactory(location.FactoryId);

        return await VerifyAsync(
            dbContext, userId, CanLogInAtLine(dbContext, location.LineId), pin, location.LineId, cancellationToken);
    }

    public async Task<LoginOutcome> LogInByNameAsync(
        string loginName, string password, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ShiftTallyDbContext>();
        var location = await dbContext.FindUserByLoginAsync(User.NormalizeLoginName(loginName), cancellationToken);

        if (location is null)
        {
            secretHasher.VerifyNothing(password);
            return LoginOutcome.Failure(ErrorCodes.WrongCredentials);
        }

        scope.ServiceProvider.GetRequiredService<FactoryContext>().SetFactory(location.FactoryId);

        return await VerifyAsync(
            dbContext, location.UserId, user => user.IsActive, password, lineId: null, cancellationToken);
    }

    private static Expression<Func<User, bool>> CanLogInAtLine(ShiftTallyDbContext dbContext, Guid lineId) =>
        user => user.IsActive
            && (user.Role == UserRole.QualityController
                || (user.Role == UserRole.TeamLeader && dbContext.UserLines.Any(
                    userLine => userLine.UserId == user.Id && userLine.LineId == lineId)));

    private async Task<LoginOutcome> VerifyAsync(
        ShiftTallyDbContext dbContext,
        Guid userId,
        Expression<Func<User, bool>> canLogIn,
        string secret,
        Guid? lineId,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        // Khóa dòng người dùng, để nhiều lần thử cùng lúc vẫn được đếm đủ.
        var user = await dbContext.Users
            .FromSql($"select * from users where id = {userId} for update")
            .SingleOrDefaultAsync(canLogIn, cancellationToken);

        if (user is null)
        {
            secretHasher.VerifyNothing(secret);
            return LoginOutcome.Failure(ErrorCodes.WrongCredentials);
        }

        var now = timeProvider.GetUtcNow();

        if (user.IsLocked(now))
        {
            return LoginOutcome.Locked(user.LockedUntil!.Value - now);
        }

        var isCorrect = secretHasher.Verify(user.SecretHash, secret);

        if (isCorrect)
        {
            user.RecordSuccessfulLogin();
        }
        else
        {
            user.RecordFailedLogin(now);
        }

        // Sai cũng phải lưu, nếu không số lần thử sẽ không bao giờ tăng.
        await dbContext.SaveChangesAsync(cancellationToken);

        var lineName = lineId is null ? null : await GetLineNameAsync(dbContext, lineId.Value, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        if (isCorrect)
        {
            return LoginOutcome.Success(new UserSession(
                user.Id, user.FactoryId, user.Name, user.Role, user.SessionVersion, lineId, lineName));
        }

        return user.IsLocked(now)
            ? LoginOutcome.Locked(user.LockedUntil!.Value - now)
            : LoginOutcome.Failure(ErrorCodes.WrongCredentials);
    }

    private static Task<string> GetLineNameAsync(
        ShiftTallyDbContext dbContext, Guid lineId, CancellationToken cancellationToken) =>
        dbContext.Lines.Where(line => line.Id == lineId).Select(line => line.Name).SingleAsync(cancellationToken);
}
