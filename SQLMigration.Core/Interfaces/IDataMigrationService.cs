using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface IDataMigrationService
{
    Task CopyTableAsync(
        ConnectionInfo source,
        ConnectionInfo target,
        string tableName,
        Action<string>? log = null);
}