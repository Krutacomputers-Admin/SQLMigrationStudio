using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface IViewMigrationService
{
    Task<List<SqlScript>> GenerateViewScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        Action<string>? log = null);
}