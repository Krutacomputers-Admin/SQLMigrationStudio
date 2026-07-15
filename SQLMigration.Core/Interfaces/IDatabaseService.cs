using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface IDatabaseService
{
    Task CreateDatabaseIfNotExistsAsync(ConnectionInfo connectionInfo);
}