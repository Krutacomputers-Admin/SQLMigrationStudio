using Microsoft.Data.SqlClient;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Database;

public class DatabaseService : IDatabaseService
{
    public async Task CreateDatabaseIfNotExistsAsync(ConnectionInfo connectionInfo)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = connectionInfo.ServerName,
            InitialCatalog = "master",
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

        var sql = $@"
IF DB_ID(@DatabaseName) IS NULL
BEGIN
    DECLARE @Sql nvarchar(max);
    SET @Sql = N'CREATE DATABASE [' + REPLACE(@DatabaseName, ']', ']]') + N']';
    EXEC(@Sql);
END";

        await using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@DatabaseName", connectionInfo.DatabaseName);

        await command.ExecuteNonQueryAsync();
    }
}