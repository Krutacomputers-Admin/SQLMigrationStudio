using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface ITableMigrationService
{
    Task<List<SqlScript>> GenerateTableScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        IEnumerable<string> tables,
        Action<string>? log = null);
}