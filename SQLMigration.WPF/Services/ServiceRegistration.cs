using Microsoft.Extensions.DependencyInjection;
using SQLMigration.Core.Interfaces;
using SQLMigration.SqlServer.Connection;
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
        services.AddSingleton<ISqlConnectionService, SqlConnectionService>();

        return services;
    }
}