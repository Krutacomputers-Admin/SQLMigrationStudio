using SQLMigration.Core.Models;

namespace SQLMigration.Core.Interfaces;

public interface ISqlConnectionService
{
    Task TestConnectionAsync(ConnectionInfo connectionInfo);
}