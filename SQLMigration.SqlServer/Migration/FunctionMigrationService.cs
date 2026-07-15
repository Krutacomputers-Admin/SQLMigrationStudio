using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using SQLMigration.Core.Interfaces;
using SQLMigration.Core.Models;

namespace SQLMigration.SqlServer.Migration;

public class FunctionMigrationService : IFunctionMigrationService
{
    public async Task<List<SqlScript>> GenerateFunctionScriptsAsync(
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

            foreach (UserDefinedFunction function in sourceDb.UserDefinedFunctions)
            {
                if (function.IsSystemObject)
                    continue;

                if (targetDb.UserDefinedFunctions.Contains(
                        function.Name,
                        function.Schema))
                {
                    log?.Invoke(
                        $"Function already exists : {function.Schema}.{function.Name}");

                    continue;
                }

                var options = new ScriptingOptions
                {
                    IncludeHeaders = false,
                    SchemaQualify = true
                };

                var scriptCollection = function.Script(options);

                foreach (string sql in scriptCollection)
                {
                    scripts.Add(new SqlScript
                    {
                        ObjectName = $"{function.Schema}.{function.Name}",
                        Script = sql
                    });
                }

                log?.Invoke(
                    $"Prepared Function : {function.Schema}.{function.Name}");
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