using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Migration;

public class ForeignKeyMigrationService : IForeignKeyMigrationService
{
    public async Task<List<SqlScript>> GenerateForeignKeyScriptsAsync(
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

                foreach (ForeignKey foreignKey in table.ForeignKeys)
                {
                    var options = new ScriptingOptions
                    {
                        DriForeignKeys = true,
                        IncludeHeaders = false,
                        SchemaQualify = true
                    };

                    var scriptCollection = foreignKey.Script(options);

                    foreach (string sql in scriptCollection)
                    {
                        scripts.Add(new SqlScript
                        {
                            ObjectName = $"{table.Schema}.{table.Name}.{foreignKey.Name}",
                            Script = sql
                        });
                    }

                    log?.Invoke($"Prepared FK {foreignKey.Name}");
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