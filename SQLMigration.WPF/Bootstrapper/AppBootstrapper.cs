using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SQLMigration.WPF.Services;

namespace SQLMigration.WPF.Bootstrapper;

/// <summary>
/// Bootstraps the SQL Migration Studio application.
/// </summary>
public sealed class AppBootstrapper
{
    /// <summary>
    /// Creates the application host.
    /// </summary>
    public IHost BuildHost()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.Configuration.AddJsonFile(
            "appsettings.json",
            optional: false,
            reloadOnChange: true);

        builder.Services.AddApplicationServices();

        return builder.Build();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<MainWindow>();
    }
}