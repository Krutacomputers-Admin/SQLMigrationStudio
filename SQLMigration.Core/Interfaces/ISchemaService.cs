using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface ISchemaService
{
    Task<List<string>> GetUserTablesAsync(ConnectionInfo connectionInfo);
}