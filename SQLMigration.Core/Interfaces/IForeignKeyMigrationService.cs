using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface IForeignKeyMigrationService
{
    Task<List<SqlScript>> GenerateForeignKeyScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        Action<string>? log = null);
}