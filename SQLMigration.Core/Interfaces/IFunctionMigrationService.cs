using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface IFunctionMigrationService
{
    Task<List<SqlScript>> GenerateFunctionScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        Action<string>? log = null);
}