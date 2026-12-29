using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ShiftTally.Core.Users;
using ShiftTally.Tests.Database;
using ShiftTally.Web;
using ShiftTally.Web.Security;

namespace ShiftTally.Tests.Web;

/// <summary>Máy chủ thật trên một cổng trống, dùng đúng cấu hình của phần mềm.</summary>
public sealed class TestWebServer : IAsyncDisposable
{
    private readonly WebApplication _app;

    private TestWebServer(WebApplication app, TestClock clock, ConcurrentQueue<string> logs)
    {
        _app = app;
        Clock = clock;
        Logs = logs;
    }

    public TestClock Clock { get; }

    public ConcurrentQueue<string> Logs { get; }

    public static async Task<TestWebServer> StartAsync(DatabaseFixture database)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = Environments.Development
        });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.AddShiftTally(database.AppConnectionString);

        var clock = new TestClock();
        var logs = new ConcurrentQueue<string>();
        builder.Services.AddSingleton<TimeProvider>(clock);
        builder.Logging.ClearProviders();
        builder.Logging.SetMinimumLevel(LogLevel.Debug);
        builder.Logging.AddProvider(new CollectingLoggerProvider(logs));

        var app = builder.Build();
        app.UseShiftTally();

        // Các chức năng cần quyền chưa có ở bước này, nên kiểm tra bằng địa chỉ thử.
        foreach (var permission in Enum.GetValues<Permission>())
        {
            app.MapGet($"/api/test/{permission}", () => Results.Ok()).RequirePermission(permission);
        }

        app.MapGet("/api/test/no-permission-declared", () => Results.Ok());

        await app.StartAsync();
        return new TestWebServer(app, clock, logs);
    }

    /// <summary>Mỗi client có cookie riêng, như một trình duyệt.</summary>
    public HttpClient CreateClient() => new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        BaseAddress = new Uri(_app.Urls.Single())
    };

    public async ValueTask DisposeAsync() => await _app.DisposeAsync();

    private sealed class CollectingLoggerProvider(ConcurrentQueue<string> logs) : ILoggerProvider, ILogger
    {
        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            logs.Enqueue(formatter(state, exception) + exception);

        public void Dispose()
        {
        }
    }
}
