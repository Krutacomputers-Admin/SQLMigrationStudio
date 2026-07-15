using Microsoft.Extensions.DependencyInjection;
using SQLMigration.Core.Interfaces;
using SQLMigration.SqlServer.Connection;
using SQLMigration.SqlServer.Database;
using SQLMigration.SqlServer.Execution;
using SQLMigration.SqlServer.Migration;
using SQLMigration.SqlServer.Schema;
namespace SQLMigration.WPF.Services;

/// <summary>
/// Registers application services.
/// </summary>
public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddSingleton<MainWindow>();
        services.AddSingleton<ISqlConnectionService, SqlConnectionService>();
        services.AddSingleton<IDatabaseService, DatabaseService>();
        services.AddSingleton<ISchemaService, SchemaService>();
        services.AddSingleton<ITableMigrationService, TableMigrationService>();
        services.AddSingleton<ScriptExecutionService>();
        services.AddSingleton<IDataMigrationService, DataMigrationService>();
        services.AddSingleton<IForeignKeyMigrationService, ForeignKeyMigrationService>();
        services.AddSingleton<IIndexMigrationService, IndexMigrationService>();
        services.AddSingleton<ISchemaMigrationService, SchemaMigrationService>();
        services.AddSingleton<IViewMigrationService, ViewMigrationService>();
        services.AddSingleton<IStoredProcedureMigrationService, StoredProcedureMigrationService>();
        services.AddSingleton<IFunctionMigrationService, FunctionMigrationService>();
        services.AddSingleton<ITriggerMigrationService, TriggerMigrationService>();

        return services;
    }
}