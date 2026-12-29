using ShiftTally.Core.Users;

namespace ShiftTally.Tests.Users;

public class RolePermissionsTests
{
    [Theory]
    [Trait("TC", "DD-02-TC06")]
    [InlineData(UserRole.TeamLeader, Permission.EnterOutput, Permission.MonitorLines)]
    [InlineData(UserRole.QualityController, Permission.RecordDefects, Permission.MonitorLines)]
    [InlineData(UserRole.Supervisor,
        Permission.EnterOutput, Permission.RecordDefects, Permission.MonitorLines, Permission.ViewReports)]
    [InlineData(UserRole.FactoryManager,
        Permission.EnterOutput, Permission.RecordDefects, Permission.MonitorLines, Permission.ViewReports,
        Permission.ManageFactory)]
    public void Role_has_exactly_the_listed_permissions(UserRole role, params Permission[] expected)
    {
        var actual = Enum.GetValues<Permission>().Where(permission => RolePermissions.IsAllowed(role, permission));

        Assert.Equal(expected.Order(), actual.Order());
    }

    [Theory]
    [Trait("TC", "DD-02-TC07")]
    [InlineData(UserRole.TeamLeader, false)]
    [InlineData(UserRole.QualityController, true)]
    [InlineData(UserRole.Supervisor, true)]
    [InlineData(UserRole.FactoryManager, true)]
    public void Only_team_leader_is_limited_to_scanned_line(UserRole role, bool canUseOtherLine)
    {
        var scannedLine = Guid.NewGuid();

        Assert.True(RolePermissions.CanUseLine(role, scannedLine, scannedLine));
        Assert.Equal(canUseOtherLine, RolePermissions.CanUseLine(role, scannedLine, Guid.NewGuid()));
    }
}
