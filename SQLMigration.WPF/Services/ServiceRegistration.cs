using Microsoft.Extensions.DependencyInjection;

namespace SQLMigration.WPF.Services;

/// <summary>
/// Registers application services.
/// </summary>
public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddSingleton<MainWindow>();

        return services;
    }
}