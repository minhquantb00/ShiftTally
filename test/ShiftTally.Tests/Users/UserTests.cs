using ShiftTally.Core.Users;

namespace ShiftTally.Tests.Users;

public class UserTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 29, 1, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Fifth_failure_locks_for_five_minutes()
    {
        var user = CreateTeamLeader();

        Fail(user, times: 4);
        Assert.False(user.IsLocked(Now));

        Fail(user, times: 1);
        Assert.True(user.IsLocked(Now));
        Assert.True(user.IsLocked(Now.AddMinutes(5).AddTicks(-1)));
        Assert.False(user.IsLocked(Now.AddMinutes(5)));
    }

    [Fact]
    public void Success_resets_failure_count()
    {
        var user = CreateTeamLeader();

        Fail(user, times: 4);
        user.RecordSuccessfulLogin();
        Fail(user, times: 4);

        Assert.False(user.IsLocked(Now));
    }

    [Fact]
    public void After_lock_ends_user_has_five_new_attempts()
    {
        var user = CreateTeamLeader();
        Fail(user, times: 5);

        for (var i = 0; i < 4; i++)
        {
            user.RecordFailedLogin(Now.AddMinutes(6));
        }

        Assert.False(user.IsLocked(Now.AddMinutes(6)));
    }

    [Theory]
    [InlineData("123456", true)]
    [InlineData("000000", true)]
    [InlineData("12345", false)]
    [InlineData("1234567", false)]
    [InlineData("12345a", false)]
    [InlineData("١٢٣٤٥٦", false)]
    [InlineData(null, false)]
    public void Pin_must_be_six_digits(string? pin, bool expected)
    {
        Assert.Equal(expected, LoginPolicy.IsValidPin(pin));
    }

    [Fact]
    public void Login_name_belongs_only_to_supervisor_and_manager()
    {
        var factoryId = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() => new User(factoryId, "Nam", UserRole.TeamLeader, "nam", "hash"));
        Assert.Throws<ArgumentException>(() => new User(factoryId, "Quản lý", UserRole.FactoryManager, null, "hash"));
        Assert.Equal("quanly", new User(factoryId, "Quản lý", UserRole.FactoryManager, " QuanLy ", "hash").LoginName);
    }

    private static User CreateTeamLeader() => new(Guid.NewGuid(), "Nam", UserRole.TeamLeader, null, "hash");

    private static void Fail(User user, int times)
    {
        for (var i = 0; i < times; i++)
        {
            user.RecordFailedLogin(Now);
        }
    }
}
