using ShiftTally.Data;
using ShiftTally.Web.Commands;

// Để chữ tiếng Việt hiện đúng trong cửa sổ lệnh Windows.
Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);

if (await DatabaseCommands.TryRunAsync(args, builder.Configuration, builder.Environment) is { } exitCode)
{
    return exitCode;
}

var connectionString = DatabaseCommands.GetConnectionString(builder.Configuration, ConnectionNames.App);
builder.Services.AddShiftTallyData(connectionString);

var app = builder.Build();

await DatabaseRoleGuard.EnsureRestrictedAsync(connectionString);

app.MapGet("/", () => "ShiftTally đang chạy");

app.Run();
return 0;
