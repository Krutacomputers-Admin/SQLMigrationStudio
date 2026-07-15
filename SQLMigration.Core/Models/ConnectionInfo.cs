namespace SQLMigration.Core.Models;

/// <summary>
/// Represents SQL Server connection information.
/// </summary>
public class ConnectionInfo
{
    public string ServerName { get; set; } = string.Empty;

    public string DatabaseName { get; set; } = string.Empty;

    public bool UseWindowsAuthentication { get; set; } = true;

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public int ConnectionTimeout { get; set; } = 15;
}