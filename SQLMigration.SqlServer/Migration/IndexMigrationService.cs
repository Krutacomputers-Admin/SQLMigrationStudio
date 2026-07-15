using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;
using Index = Microsoft.SqlServer.Management.Smo.Index;

namespace SQLMigration.SqlServer.Migration;

public class IndexMigrationService : IIndexMigrationService
{
    public async Task<List<SqlScript>> GenerateIndexScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        Action<string>? log = null)
    {
        return await Task.Run(() =>
        {
            var scripts = new List<SqlScript>();

            var sourceServer = new Server(CreateServerConnection(source));

            var sourceDb = sourceServer.Databases[source.DatabaseName]
                ?? throw new Exception($"Source database '{source.DatabaseName}' not found.");

            foreach (Table table in sourceDb.Tables)
            {
                // Skip system tables
                if (table.IsSystemObject)
                    continue;

                foreach (Index index in table.Indexes)
                {
                    var options = new ScriptingOptions
                    {
                        Indexes = true,
                        ClusteredIndexes = true,
                        NonClusteredIndexes = true,
                        IncludeHeaders = false
                    };

                    var scriptCollection = index.Script(options);

                    foreach (string sql in scriptCollection)
                    {
                        scripts.Add(new SqlScript
                        {
                            ObjectName = $"{table.Schema}.{table.Name}.{index.Name}",
                            Script = sql
                        });
                    }

                    log?.Invoke($"Prepared Index {index.Name}");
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