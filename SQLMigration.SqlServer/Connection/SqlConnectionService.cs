using Microsoft.Data.SqlClient;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Connection;

public class SqlConnectionService : ISqlConnectionService
{
    public async Task TestConnectionAsync(ConnectionInfo connectionInfo)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = connectionInfo.ServerName,
            InitialCatalog = connectionInfo.DatabaseName,
            ConnectTimeout = connectionInfo.ConnectionTimeout,
            TrustServerCertificate = true
        };

        if (connectionInfo.UseWindowsAuthentication)
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            builder.UserID = connectionInfo.UserName;
            builder.Password = connectionInfo.Password;
        }

        await using var connection = new SqlConnection(builder.ConnectionString);

        await connection.OpenAsync();
    }
}