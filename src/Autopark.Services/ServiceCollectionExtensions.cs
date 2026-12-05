using Autopark.Services.Dashboard;
using Autopark.Services.Vehicles;
using Microsoft.Extensions.DependencyInjection;

namespace Autopark.Services;

/// <summary>
/// Регистрира всички услуги от този слой в DI контейнера на ASP.NET Core.
/// Program.cs извиква само builder.Services.AddAutoparkServices() –
/// когато добавим нова услуга, я записваме тук, на едно място.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAutoparkServices(this IServiceCollection services)
    {
        // Scoped = един обект на HTTP заявка (както и DbContext).
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IVehicleService, VehicleService>();

        return services;
    }
}
