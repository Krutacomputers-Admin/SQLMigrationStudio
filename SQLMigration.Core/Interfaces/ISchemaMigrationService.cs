using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface ISchemaMigrationService
{
    Task<List<SqlScript>> GenerateSchemaScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        Action<string>? log = null);
}