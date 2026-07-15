using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Migration;

public class TriggerMigrationService : ITriggerMigrationService
{
    public async Task<List<SqlScript>> GenerateTriggerScriptsAsync(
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

            foreach (Table table in sourceDb.Tables)
            {
                if (table.IsSystemObject)
                    continue;

                foreach (Trigger trigger in table.Triggers)
                {
                    if (targetDb.Tables[table.Name, table.Schema]?
                            .Triggers.Contains(trigger.Name) == true)
                    {
                        log?.Invoke(
                            $"Trigger already exists : {table.Schema}.{table.Name}.{trigger.Name}");

                        continue;
                    }

                    var options = new ScriptingOptions
                    {
                        IncludeHeaders = false,
                        SchemaQualify = true
                    };

                    var scriptCollection = trigger.Script(options);

                    foreach (string sql in scriptCollection)
                    {
                        scripts.Add(new SqlScript
                        {
                            ObjectName =
                                $"{table.Schema}.{table.Name}.{trigger.Name}",
                            Script = sql
                        });
                    }

                    log?.Invoke(
                        $"Prepared Trigger : {table.Schema}.{table.Name}.{trigger.Name}");
                }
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