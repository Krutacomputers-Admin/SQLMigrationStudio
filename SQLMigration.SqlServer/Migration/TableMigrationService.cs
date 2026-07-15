using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Migration;

public class TableMigrationService : ITableMigrationService
{
    public async Task<List<SqlScript>> GenerateTableScriptsAsync(
                                            ConnectionInfo source,
                                            ConnectionInfo target,
                                            IEnumerable<string> tables,
                                            Action<string>? log = null)
    {
        var scripts = new List<SqlScript>();

        await Task.Run(() =>
        {
            var sourceServer = new Server(CreateServerConnection(source));
            var targetServer = new Server(CreateServerConnection(target));

            var sourceDb = sourceServer.Databases[source.DatabaseName];
            var targetDb = targetServer.Databases[target.DatabaseName];

            if (sourceDb == null)
                throw new Exception($"Source database '{source.DatabaseName}' not found.");

            if (targetDb == null)
                throw new Exception($"Target database '{target.DatabaseName}' not found.");

            foreach (var fullName in tables)
            {
                try
                {

                    var parts = fullName.Split('.');

                    var schema = parts[0];
                    var tableName = parts[1];

                    if (targetDb.Tables.Contains(tableName, schema))
                    {
                        log?.Invoke($"Skipped {fullName} (already exists)");
                        continue;
                    }

                    var table = sourceDb.Tables[tableName, schema];

                    if (table == null)
                        continue;

                    var scripting = new ScriptingOptions
                    {
                        SchemaQualify = true,
                        DriPrimaryKey = true,
                        DriForeignKeys = false,
                        DriIndexes = true,
                        DriDefaults = true,
                        Indexes = true,
                        Triggers = false,
                        ClusteredIndexes = true,
                        NonClusteredIndexes = true,
                        NoFileGroup = true
                    };

                    var script = table.Script(scripting);

                    foreach (string sql in script)
                    {
                        scripts.Add(new SqlScript
                        {
                            ObjectName = fullName,
                            Script = sql
                        });
                    }

                    log?.Invoke($"Created {fullName}");
                }
                catch (Exception ex)
                {
                    log?.Invoke($"!!! Error occurred while creating table {fullName} *** {ex.Message} {ex.InnerException?.Message}");
                }
            }
        });

        return scripts;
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