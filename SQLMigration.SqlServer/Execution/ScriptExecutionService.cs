using Microsoft.Data.SqlClient;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Execution;

public class ScriptExecutionService
{
    public async Task ExecuteAsync(
        ConnectionInfo target,
        IEnumerable<SqlScript> scripts,
        Action<string>? log = null)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = target.ServerName,
            InitialCatalog = target.DatabaseName,
            ConnectTimeout = target.ConnectionTimeout,
            TrustServerCertificate = true
        };

        if (target.UseWindowsAuthentication)
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            builder.UserID = target.UserName;
            builder.Password = target.Password;
        }

        await using var connection =
            new SqlConnection(builder.ConnectionString);

        await connection.OpenAsync();

        foreach (var script in scripts)
        {
            await using var command =
                new SqlCommand(script.Script, connection);

            await command.ExecuteNonQueryAsync();

            log?.Invoke($"Created {script.ObjectName}");
        }
    }
}