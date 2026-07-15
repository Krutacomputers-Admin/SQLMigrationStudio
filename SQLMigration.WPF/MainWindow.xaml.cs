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
    private readonly IDatabaseService _databaseService;
    private readonly ISchemaService _schemaService;
    public MainWindow(
        ISqlConnectionService connectionService,
        IDatabaseService databaseService,
        ISchemaService schemaService)
    {
        InitializeComponent();

        _connectionService = connectionService;
        _databaseService = databaseService;
        _schemaService = schemaService;

        rbEntireDatabase.Checked += MigrationMode_Checked;
        rbSingleTable.Checked += MigrationMode_Checked;

        btnTestSource.Click += BtnTestSource_Click;
        btnTestTarget.Click += BtnTestTarget_Click;
        btnStartMigration.Click += BtnStartMigration_Click;
        btnExit.Click += BtnExit_Click;

        MigrationMode_Checked(this, new RoutedEventArgs());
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

    private void MigrationMode_Checked(object sender, RoutedEventArgs e)
    {
        txtTableName.IsEnabled = rbSingleTable.IsChecked ?? false;

        if (!txtTableName.IsEnabled)
        {
            txtTableName.Clear();
        }
    }

    private void BtnExit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txtSourceServer.Text))
        {
            MessageBox.Show("Please enter the Source SQL Server.",
                "Validation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            txtSourceServer.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtSourceDatabase.Text))
        {
            MessageBox.Show("Please enter the Source Database.",
                "Validation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            txtSourceDatabase.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtTargetServer.Text))
        {
            MessageBox.Show("Please enter the Target SQL Server.",
                "Validation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            txtTargetServer.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtTargetDatabase.Text))
        {
            MessageBox.Show("Please enter the Target Database.",
                "Validation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            txtTargetDatabase.Focus();
            return false;
        }

        if (!int.TryParse(txtTimeout.Text, out int timeout) || timeout <= 0)
        {
            MessageBox.Show("Please enter a valid timeout.",
                "Validation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            txtTimeout.Focus();
            return false;
        }

        if (rbSingleTable.IsChecked == true &&
            string.IsNullOrWhiteSpace(txtTableName.Text))
        {
            MessageBox.Show("Please enter the table name.",
                "Validation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            txtTableName.Focus();
            return false;
        }

        return true;
    }

    private async void BtnStartMigration_Click(object? sender, RoutedEventArgs e)
    {
        if (!ValidateInput())
            return;

        txtStatus.Text = "Validating connections...";

        var source = new ConnectionInfo
        {
            ServerName = txtSourceServer.Text.Trim(),
            DatabaseName = txtSourceDatabase.Text.Trim(),
            UseWindowsAuthentication = rbSourceWindows.IsChecked == true,
            UserName = txtSourceUser.Text.Trim(),
            Password = txtSourcePassword.Password,
            ConnectionTimeout = int.Parse(txtTimeout.Text)
        };

        var target = new ConnectionInfo
        {
            ServerName = txtTargetServer.Text.Trim(),
            DatabaseName = txtTargetDatabase.Text.Trim(),
            UseWindowsAuthentication = rbTargetWindows.IsChecked == true,
            UserName = txtTargetUser.Text.Trim(),
            Password = txtTargetPassword.Password,
            ConnectionTimeout = int.Parse(txtTimeout.Text)
        };

        try
        {
            Mouse.OverrideCursor = Cursors.Wait;

            await _connectionService.TestConnectionAsync(source);
            //await _connectionService.TestConnectionAsync(target);

            txtStatus.Text = "Checking target database...";

            await _databaseService.CreateDatabaseIfNotExistsAsync(target);

            //MessageBox.Show(
            //    "Target database is ready.\n\nThe next step is schema migration.",
            //    "Success",
            //    MessageBoxButton.OK,
            //    MessageBoxImage.Information);

            txtStatus.Text = "Target database ready.";

            var tables = await _schemaService.GetUserTablesAsync(source);

            txtLog.AppendText(
    $"Found {tables.Count} tables.{Environment.NewLine}");

            foreach (var table in tables)
            {
                txtLog.AppendText($"{table}{Environment.NewLine}");
            }

            txtLog.ScrollToEnd();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Connection Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            txtStatus.Text = "Validation failed.";
        }
        finally
        {
            Mouse.OverrideCursor = null;
        }
    }
}