using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface IIndexMigrationService
{
    Task<List<SqlScript>> GenerateIndexScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        Action<string>? log = null);
}