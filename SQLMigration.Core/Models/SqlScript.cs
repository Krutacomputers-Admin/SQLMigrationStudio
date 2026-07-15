namespace SQLMigration.Core.Models;

/// <summary>
/// Represents a SQL script to be executed.
/// </summary>
public class SqlScript
{
    public string ObjectName { get; set; } = string.Empty;

    public string Script { get; set; } = string.Empty;
}