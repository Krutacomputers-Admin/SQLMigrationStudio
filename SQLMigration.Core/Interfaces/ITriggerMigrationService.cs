using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface ITriggerMigrationService
{
    Task<List<SqlScript>> GenerateTriggerScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        Action<string>? log = null);
}