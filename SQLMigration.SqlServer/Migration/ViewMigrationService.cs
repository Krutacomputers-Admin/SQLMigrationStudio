using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Migration;

public class ViewMigrationService : IViewMigrationService
{
    public async Task<List<SqlScript>> GenerateViewScriptsAsync(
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

            foreach (View view in sourceDb.Views)
            {
                if (view.IsSystemObject)
                    continue;

                if (targetDb.Views.Contains(view.Name, view.Schema))
                {
                    log?.Invoke($"View already exists : {view.Schema}.{view.Name}");
                    continue;
                }

                var options = new ScriptingOptions
                {
                    IncludeHeaders = false,
                    SchemaQualify = true
                };

                var scriptCollection = view.Script(options);

                foreach (string sql in scriptCollection)
                {
                    scripts.Add(new SqlScript
                    {
                        ObjectName = $"{view.Schema}.{view.Name}",
                        Script = sql
                    });
                }

                log?.Invoke($"Prepared view : {view.Schema}.{view.Name}");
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