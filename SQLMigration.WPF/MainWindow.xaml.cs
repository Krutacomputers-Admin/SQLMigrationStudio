using Microsoft.Extensions.DependencyInjection;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;
using System.Windows;
using System.Windows.Input;

namespace SQLMigration.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly ISqlConnectionService _connectionService;

    public MainWindow(ISqlConnectionService connectionService)
    {
        InitializeComponent();

        _connectionService = connectionService;

        btnTestSource.Click += BtnTestSource_Click;
        btnTestTarget.Click += BtnTestTarget_Click;
        //btnExit.Click += BtnExit_Click;
    }

private async void BtnTestSource_Click(object sender, RoutedEventArgs e)
{
    var connection = new ConnectionInfo
    {
        ServerName = txtSourceServer.Text.Trim(),
        DatabaseName = txtSourceDatabase.Text.Trim(),
        UseWindowsAuthentication = rbSourceWindows.IsChecked == true,
        UserName = txtSourceUser.Text.Trim(),
        Password = txtSourcePassword.Password,
        ConnectionTimeout = 15
    };

    await TestConnectionAsync(
        connection,
        "Source connection successful.",
        "Source connection failed.");
}
    private async void BtnTestTarget_Click(object sender, RoutedEventArgs e)
    {
        var connection = new ConnectionInfo
        {
            ServerName = txtTargetServer.Text.Trim(),
            DatabaseName = txtTargetDatabase.Text.Trim(),
            UseWindowsAuthentication = rbTargetWindows.IsChecked == true,
            UserName = txtTargetUser.Text.Trim(),
            Password = txtTargetPassword.Password,
            ConnectionTimeout = 15
        };

        await TestConnectionAsync(
            connection,
            "Target connection successful.",
            "Target connection failed.");
    }
    private async Task TestConnectionAsync(
    ConnectionInfo connectionInfo,
    string successStatus,
    string failureStatus)
    {
        try
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;

            await _connectionService.TestConnectionAsync(connectionInfo);

            MessageBox.Show(
                "Connection successful.",
                "SQL Migration Studio",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            txtStatus.Text = successStatus;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Connection Failed",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            txtStatus.Text = failureStatus;
        }
        finally
        {
            Mouse.OverrideCursor = null;
        }
    }

    private void BtnExit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}