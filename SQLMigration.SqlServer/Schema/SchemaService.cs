using Microsoft.Data.SqlClient;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Schema;

public class SchemaService : ISchemaService
{
    public async Task<List<string>> GetUserTablesAsync(ConnectionInfo connectionInfo)
    {
        var tables = new List<string>();

        // If you skipped SqlConnectionFactory, use your existing connection creation code here.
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

        const string sql = @"
SELECT TABLE_SCHEMA,
       TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE='BASE TABLE'
ORDER BY TABLE_SCHEMA,TABLE_NAME";

        await using var command = new SqlCommand(sql, connection);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            tables.Add($"{reader.GetString(0)}.{reader.GetString(1)}");
        }

        return tables;
    }
}