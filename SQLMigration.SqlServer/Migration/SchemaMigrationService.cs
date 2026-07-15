using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Migration;

public class SchemaMigrationService : ISchemaMigrationService
{
    public async Task<List<SqlScript>> GenerateSchemaScriptsAsync(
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

            foreach (Microsoft.SqlServer.Management.Smo.Schema schema in sourceDb.Schemas)
            {
                if (schema.IsSystemObject)
                    continue;

                if (schema.Name.Equals("dbo", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (targetDb.Schemas.Contains(schema.Name))
                {
                    log?.Invoke($"Schema already exists : {schema.Name}");
                    continue;
                }

                var scriptingOptions = new ScriptingOptions
                {
                    IncludeHeaders = false
                };

                var scriptCollection = schema.Script(scriptingOptions);

                foreach (string sql in scriptCollection)
                {
                    scripts.Add(new SqlScript
                    {
                        ObjectName = schema.Name,
                        Script = sql
                    });
                }

                log?.Invoke($"Prepared schema : {schema.Name}");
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