using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface IStoredProcedureMigrationService
{
    Task<List<SqlScript>> GenerateStoredProcedureScriptsAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        Action<string>? log = null);
}