using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ShiftTally.Data;

public static class ShiftTallyDataExtensions
{
    public static IServiceCollection AddShiftTallyData(this IServiceCollection services, string connectionString)
    {
        services.AddScoped<FactoryContext>();
        services.AddDbContext<ShiftTallyDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}
