using Microsoft.Data.SqlClient;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Migration;

public class DataMigrationService : IDataMigrationService
{
    public async Task CopyTableAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        string tableName,
        Action<string>? log = null)
    {
        await using var sourceConnection = CreateConnection(source);
        await using var targetConnection = CreateConnection(target);

        await sourceConnection.OpenAsync();
        await targetConnection.OpenAsync();

        var parts = tableName.Split('.');

        var schema = parts[0];
        var table = parts[1];

        var selectSql =
            $"SELECT * FROM [{schema}].[{table}]";

        await using var selectCommand =
            new SqlCommand(selectSql, sourceConnection);

        await using var reader =
            await selectCommand.ExecuteReaderAsync();

        using var bulkCopy = new SqlBulkCopy(
            targetConnection,
            SqlBulkCopyOptions.KeepIdentity,
            null);

        bulkCopy.DestinationTableName = tableName;
        bulkCopy.BatchSize = 5000;
        bulkCopy.BulkCopyTimeout = source.ConnectionTimeout;

        await bulkCopy.WriteToServerAsync(reader);

        log?.Invoke($"Copied data : {tableName}");
    }

    private static SqlConnection CreateConnection(ConnectionInfo info)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = info.ServerName,
            InitialCatalog = info.DatabaseName,
            ConnectTimeout = info.ConnectionTimeout,
            TrustServerCertificate = true
        };

        if (info.UseWindowsAuthentication)
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            builder.UserID = info.UserName;
            builder.Password = info.Password;
        }

        return new SqlConnection(builder.ConnectionString);
    }
}