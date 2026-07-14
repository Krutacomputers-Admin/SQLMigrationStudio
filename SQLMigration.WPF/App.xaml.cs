using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SQLMigration.WPF.Bootstrapper;
using System.Windows;

namespace SQLMigration.WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var bootstrapper = new AppBootstrapper();

        _host = bootstrapper.BuildHost();

        await _host.StartAsync();

        var mainWindow = _host.Services.GetRequiredService<MainWindow>();

        MainWindow = mainWindow;

        MainWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host != null)
        {
            await _host.StopAsync();

            _host.Dispose();
        }

        base.OnExit(e);
    }
}