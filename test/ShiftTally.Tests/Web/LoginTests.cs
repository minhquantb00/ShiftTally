using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ShiftTally.Core;
using ShiftTally.Core.Setup;
using ShiftTally.Core.Users;
using ShiftTally.Tests.Database;
using ShiftTally.Web.Features.Login;
using ShiftTally.Web.Security;

namespace ShiftTally.Tests.Web;

[Collection(DatabaseCollection.Name)]
public class LoginTests(DatabaseFixture database) : IAsyncLifetime
{
    private const string Pin = "482915";
    private const string Password = "Mat-khau-kiem-thu-91";

    private static readonly SecretHasher Hasher = new();

    private TestWebServer _server = null!;
    private Site _site = null!;

    public async Task InitializeAsync()
    {
        _server = await TestWebServer.StartAsync(database);
        _site = await CreateSiteAsync();
    }

    public async Task DisposeAsync() => await _server.DisposeAsync();

    [Fact]
    public async Task Line_screen_lists_its_team_leader_and_all_quality_controllers()
    {
        using var client = _server.CreateClient();

        var screen = await client.GetFromJsonAsync<LineLoginScreenResponse>($"/api/line-login/{_site.QrToken}");

        Assert.Equal("Line 1", screen!.LineName);
        Assert.Equal(["Lan", "Nam"], screen.Users.Select(user => user.Name));
    }

    [Fact]
    [Trait("TC", "DD-02-TC01")]
    public async Task Correct_pin_opens_session_on_scanned_line()
    {
        using var client = _server.CreateClient();

        var response = await LogInAtLineAsync(client, _site.TeamLeaderId, Pin);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            new SessionResponse("Nam", nameof(UserRole.TeamLeader), "Line 1", CanManageFactory: false),
            await client.GetFromJsonAsync<SessionResponse>("/api/session"));

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("TC", "DD-02-TC02")]
    public async Task Five_wrong_pins_lock_the_account_until_time_passes()
    {
        using var client = _server.CreateClient();

        for (var i = 0; i < 4; i++)
        {
            await AssertErrorAsync(
                await LogInAtLineAsync(client, _site.TeamLeaderId, "000000"), 401, ErrorCodes.WrongCredentials);
        }

        await AssertErrorAsync(
            await LogInAtLineAsync(client, _site.TeamLeaderId, "000000"), 423, ErrorCodes.AccountLocked);
        await AssertErrorAsync(
            await LogInAtLineAsync(client, _site.TeamLeaderId, Pin), 423, ErrorCodes.AccountLocked);

        _server.Clock.Advance(LoginPolicy.LockDuration + TimeSpan.FromSeconds(1));

        Assert.Equal(HttpStatusCode.OK, (await LogInAtLineAsync(client, _site.TeamLeaderId, Pin)).StatusCode);
    }

    [Fact]
    [Trait("TC", "DD-02-TC03")]
    public async Task Wrong_pins_sent_at_the_same_time_are_all_counted()
    {
        using var client = _server.CreateClient();

        var responses = await Task.WhenAll(
            Enumerable.Range(0, 10).Select(_ => LogInAtLineAsync(client, _site.TeamLeaderId, "000000")));

        Assert.Equal(4, responses.Count(response => response.StatusCode == HttpStatusCode.Unauthorized));
        Assert.Equal(6, responses.Count(response => (int)response.StatusCode == 423));
    }

    [Fact]
    [Trait("TC", "DD-02-TC04")]
    public async Task User_of_another_line_or_factory_cannot_log_in()
    {
        using var client = _server.CreateClient();
        var otherSite = await CreateSiteAsync();

        foreach (var userId in new[] { _site.OtherTeamLeaderId, otherSite.TeamLeaderId, _site.ManagerId, Guid.NewGuid() })
        {
            await AssertErrorAsync(await LogInAtLineAsync(client, userId, Pin), 401, ErrorCodes.WrongCredentials);
        }
    }

    [Theory]
    [Trait("TC", "DD-02-TC05")]
    [InlineData("update users set is_active = false where id = '{user}'")]
    [InlineData("update users set session_version = session_version + 1 where id = '{user}'")]
    [InlineData("delete from user_lines where user_id = '{user}'")]
    [InlineData("update lines set is_active = false where id = '{line}'")]
    public async Task Session_ends_as_soon_as_access_is_removed(string change)
    {
        using var client = _server.CreateClient();
        await LogInAtLineAsync(client, _site.TeamLeaderId, Pin);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/session")).StatusCode);

        await database.ExecuteAsOwnerAsync(change
            .Replace("{user}", _site.TeamLeaderId.ToString())
            .Replace("{line}", _site.LineId.ToString()));

        await AssertErrorAsync(await client.GetAsync("/api/session"), 401, ErrorCodes.NotAuthenticated);
    }

    [Theory]
    [Trait("TC", "DD-02-TC06")]
    [InlineData(UserRole.TeamLeader)]
    [InlineData(UserRole.QualityController)]
    [InlineData(UserRole.Supervisor)]
    [InlineData(UserRole.FactoryManager)]
    public async Task Server_enforces_permission_table(UserRole role)
    {
        using var client = _server.CreateClient();
        await LogInAsAsync(client, role);

        foreach (var permission in Enum.GetValues<Permission>())
        {
            var response = await client.GetAsync($"/api/test/{permission}");

            if (RolePermissions.IsAllowed(role, permission))
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
            else
            {
                await AssertErrorAsync(response, 403, ErrorCodes.NotAllowed);
            }
        }
    }

    [Fact]
    public async Task Admin_page_opens_only_for_manager()
    {
        using var visitor = _server.CreateClient();
        var redirect = await visitor.GetAsync("/admin");
        Assert.Equal(HttpStatusCode.Redirect, redirect.StatusCode);
        Assert.Equal("/login", redirect.Headers.Location!.OriginalString);

        foreach (var role in Enum.GetValues<UserRole>())
        {
            using var client = _server.CreateClient();
            await LogInAsAsync(client, role);

            var expected = role is UserRole.FactoryManager ? HttpStatusCode.OK : HttpStatusCode.Forbidden;
            Assert.Equal(expected, (await client.GetAsync("/admin")).StatusCode);
        }
    }

    [Fact]
    public async Task Api_without_declared_permission_still_requires_login()
    {
        using var client = _server.CreateClient();

        await AssertErrorAsync(
            await client.GetAsync("/api/test/no-permission-declared"), 401, ErrorCodes.NotAuthenticated);
    }

    [Fact]
    [Trait("TC", "DD-02-TC08")]
    public async Task Logs_contain_no_secrets()
    {
        using var client = _server.CreateClient();
        var response = await LogInAtLineAsync(client, _site.TeamLeaderId, Pin);
        await LogInAsAsync(client, UserRole.FactoryManager);
        await client.PostAsJsonAsync("/api/login", new { loginName = _site.ManagerLogin, password = "sai-mat-khau-77" });

        var cookieValue = Assert.Single(response.Headers.GetValues("Set-Cookie")).Split('=', ';')[1];
        var logs = string.Join('\n', _server.Logs);

        Assert.NotEmpty(logs);
        Assert.DoesNotContain(Pin, logs);
        Assert.DoesNotContain(Password, logs);
        Assert.DoesNotContain("sai-mat-khau-77", logs);
        Assert.DoesNotContain(cookieValue, logs);
    }

    [Fact]
    public async Task Unknown_login_name_gets_same_answer_as_wrong_password()
    {
        using var client = _server.CreateClient();

        var unknown = await client.PostAsJsonAsync("/api/login", new { loginName = "khong-co", password = Password });
        var wrong = await client.PostAsJsonAsync("/api/login", new { loginName = _site.ManagerLogin, password = "sai" });

        Assert.Equal(await ReadTitleAsync(unknown), await ReadTitleAsync(wrong));
        Assert.Equal(unknown.StatusCode, wrong.StatusCode);
    }

    [Fact]
    public async Task Login_name_ignores_case_and_spaces()
    {
        using var client = _server.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/login", new { loginName = $" {_site.ManagerLogin.ToUpperInvariant()} ", password = Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    [Trait("TC", "DD-01-TC07")]
    public async Task Old_qr_or_retired_line_is_rejected()
    {
        using var client = _server.CreateClient();
        await AssertErrorAsync(await client.GetAsync("/api/line-login/khong-co"), 404, ErrorCodes.QrNotValid);

        await database.ExecuteAsOwnerAsync($"update lines set qr_token = 'moi-{_site.LineId}' where id = '{_site.LineId}'");

        await AssertErrorAsync(await client.GetAsync($"/api/line-login/{_site.QrToken}"), 404, ErrorCodes.QrNotValid);
        await AssertErrorAsync(await LogInAtLineAsync(client, _site.TeamLeaderId, Pin), 404, ErrorCodes.QrNotValid);
    }

    [Fact]
    public async Task Logged_in_browser_can_scan_line_of_another_factory()
    {
        using var client = _server.CreateClient();
        var otherSite = await CreateSiteAsync();
        await LogInAtLineAsync(client, _site.TeamLeaderId, Pin);

        var response = await client.PostAsJsonAsync(
            $"/api/line-login/{otherSite.QrToken}", new { userId = otherSite.TeamLeaderId, pin = Pin });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/session")).StatusCode);
    }

    [Fact]
    public async Task Session_ends_after_twelve_hours()
    {
        using var client = _server.CreateClient();
        await LogInAsAsync(client, UserRole.Supervisor);

        _server.Clock.Advance(LoginPolicy.SessionDuration - TimeSpan.FromMinutes(1));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/session")).StatusCode);

        _server.Clock.Advance(TimeSpan.FromMinutes(2));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/session")).StatusCode);
    }

    [Fact]
    public async Task Logout_ends_session()
    {
        using var client = _server.CreateClient();
        await LogInAsAsync(client, UserRole.Supervisor);

        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/api/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/session")).StatusCode);
    }

    [Theory]
    [InlineData("Sec-Fetch-Site", "cross-site", false)]
    [InlineData("Sec-Fetch-Site", "same-origin", true)]
    [InlineData("Origin", "https://trang-khac.example", false)]
    public async Task Request_from_another_site_cannot_change_data(string header, string value, bool isAccepted)
    {
        using var client = _server.CreateClient();
        await LogInAsAsync(client, UserRole.Supervisor);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/logout");
        request.Headers.Add(header, value);
        var response = await client.SendAsync(request);

        Assert.Equal(isAccepted ? HttpStatusCode.NoContent : HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("""{"userId":"khong-phai-ma","pin":"482915"}""")]
    [InlineData("""{"userId":"00000000-0000-0000-0000-000000000000","pin":"12ab"}""")]
    [InlineData("{}")]
    [InlineData("khong phai json")]
    public async Task Malformed_request_is_rejected(string body)
    {
        using var client = _server.CreateClient();
        using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

        await AssertErrorAsync(
            await client.PostAsync($"/api/line-login/{_site.QrToken}", content), 400, ErrorCodes.InvalidRequest);
    }

    private Task<HttpResponseMessage> LogInAtLineAsync(HttpClient client, Guid userId, string pin) =>
        client.PostAsJsonAsync($"/api/line-login/{_site.QrToken}", new { userId, pin });

    private async Task LogInAsAsync(HttpClient client, UserRole role)
    {
        var response = role switch
        {
            UserRole.TeamLeader => await LogInAtLineAsync(client, _site.TeamLeaderId, Pin),
            UserRole.QualityController => await LogInAtLineAsync(client, _site.QualityControllerId, Pin),
            _ => await client.PostAsJsonAsync("/api/login", new
            {
                loginName = role is UserRole.Supervisor ? _site.SupervisorLogin : _site.ManagerLogin,
                password = Password
            })
        };

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task AssertErrorAsync(HttpResponseMessage response, int status, string code)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal((status, code), ((int)response.StatusCode, body.GetProperty("code").GetString()));
        Assert.False(string.IsNullOrEmpty(body.GetProperty("title").GetString()));
    }

    private static async Task<string?> ReadTitleAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("title").GetString();

    private async Task<Site> CreateSiteAsync()
    {
        var factory = await database.CreateFactoryAsync();
        var suffix = factory.Id.ToString("N");
        var otherLine = new Line(factory.Id, "Line 2");
        var teamLeader = new User(factory.Id, "Nam", UserRole.TeamLeader, null, Hasher.Hash(Pin));
        var otherTeamLeader = new User(factory.Id, "Hoa", UserRole.TeamLeader, null, Hasher.Hash(Pin));
        var qualityController = new User(factory.Id, "Lan", UserRole.QualityController, null, Hasher.Hash(Pin));
        var supervisor = new User(
            factory.Id, "Quản đốc", UserRole.Supervisor, $"quandoc-{suffix}", Hasher.Hash(Password));
        var manager = new User(
            factory.Id, "Quản lý", UserRole.FactoryManager, $"quanly-{suffix}", Hasher.Hash(Password));

        await using var context = database.CreateAppContext(factory.Id);
        await using var transaction = await context.Database.BeginTransactionAsync();
        context.AddRange(
            otherLine, teamLeader, otherTeamLeader, qualityController, supervisor, manager,
            new UserLine(factory.Id, teamLeader.Id, factory.LineId),
            new UserLine(factory.Id, otherTeamLeader.Id, otherLine.Id));
        await context.SaveChangesAsync();
        var line = await context.Lines.FindAsync(factory.LineId);
        await transaction.CommitAsync();

        return new Site(
            factory.LineId, line!.QrToken, teamLeader.Id, otherTeamLeader.Id, qualityController.Id, manager.Id,
            supervisor.LoginName!, manager.LoginName!);
    }

    private sealed record Site(
        Guid LineId,
        string QrToken,
        Guid TeamLeaderId,
        Guid OtherTeamLeaderId,
        Guid QualityControllerId,
        Guid ManagerId,
        string SupervisorLogin,
        string ManagerLogin);
}
