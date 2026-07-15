using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Migration;

public class StoredProcedureMigrationService : IStoredProcedureMigrationService
{
    public async Task<List<SqlScript>> GenerateStoredProcedureScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        Action<string>? log = null)
    {
        return await Task.Run(() =>
        {
            var scripts = new List<SqlScript>();

            var sourceServer = new Server(CreateServerConnection(source));
            var targetServer = new Server(CreateServerConnection(target));

            var sourceDb = sourceServer.Databases[source.DatabaseName]
                ?? throw new Exception($"Source database '{source.DatabaseName}' not found.");

            var targetDb = targetServer.Databases[target.DatabaseName]
                ?? throw new Exception($"Target database '{target.DatabaseName}' not found.");

            foreach (StoredProcedure procedure in sourceDb.StoredProcedures)
            {
                if (procedure.IsSystemObject)
                    continue;

                if (targetDb.StoredProcedures.Contains(
                    procedure.Name,
                    procedure.Schema))
                {
                    log?.Invoke(
                        $"Stored Procedure already exists : {procedure.Schema}.{procedure.Name}");

                    continue;
                }

                var options = new ScriptingOptions
                {
                    IncludeHeaders = false,
                    SchemaQualify = true
                };

                var scriptCollection = procedure.Script(options);

                foreach (string sql in scriptCollection)
                {
                    scripts.Add(new SqlScript
                    {
                        ObjectName = $"{procedure.Schema}.{procedure.Name}",
                        Script = sql
                    });
                }

                log?.Invoke(
                    $"Prepared Stored Procedure : {procedure.Schema}.{procedure.Name}");
            }
            return scripts;
        });
    }

    private static ServerConnection CreateServerConnection(ConnectionInfo info)
    {
        if (info.UseWindowsAuthentication)
        {
            return new ServerConnection(info.ServerName)
            {
                LoginSecure = true
            };
        }

        return new ServerConnection(
            info.ServerName,
            info.UserName,
            info.Password);
    }
}