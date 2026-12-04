using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SparkleECom.Api.Ecom;

/// <summary>
/// Creates missing tblEcom tables and adds missing columns on those tables only.
/// It never drops a column and never runs a statement against an old ERP table.
/// </summary>
public class EcomSchemaBootstrap : IHostedService
{
    private static readonly string[] ForbiddenInScript = { "ALTER", "DROP", "UPDATE", "DELETE", "TRUNCATE", "MERGE", "INSERT", "EXEC", "EXECUTE" };
    private static readonly string[] GuardTables = { "tblInvoice", "tblLabelledStock", "tblCustomer", "tblSKU", "tblCategory" };
    private static readonly Regex EcomTableName = new(@"^tblEcom[A-Za-z0-9]+$", RegexOptions.Compiled);
    private static readonly Regex SqlName = new(@"^[A-Za-z][A-Za-z0-9_]*$", RegexOptions.Compiled);

    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<EcomSchemaBootstrap> _logger;

    public EcomSchemaBootstrap(
        IConfiguration configuration,
        IWebHostEnvironment environment,
        IServiceScopeFactory scopes,
        ILogger<EcomSchemaBootstrap> logger)
    {
        _configuration = configuration;
        _environment = environment;
        _scopes = scopes;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var path = Path.Combine(_environment.ContentRootPath, "Ecom", "ecom-tables.sql");
        if (!File.Exists(path))
            path = Path.Combine(AppContext.BaseDirectory, "Ecom", "ecom-tables.sql");

        var sql = await File.ReadAllTextAsync(path, cancellationToken);
        EnsureScriptIsAdditive(sql);

        var connectionString = _configuration.GetConnectionString("Database");
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var before = await ColumnCounts(connection, GuardTables, cancellationToken);

        await using (var command = new SqlCommand(sql, connection) { CommandTimeout = 60 })
        {
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await using var scope = _scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<EcomDbContext>();
        var added = await SyncEcomColumns(connection, db, cancellationToken);

        var after = await ColumnCounts(connection, GuardTables, cancellationToken);
        foreach (var table in GuardTables)
        {
            if (before[table] != after[table])
                throw new InvalidOperationException($"Stopped. Old table {table} changed from {before[table]} columns to {after[table]}.");
        }

        if (added.Count == 0)
            _logger.LogInformation("E-com column sync: no new columns. Old ERP tables were not changed.");
        else
            _logger.LogInformation("E-com columns added: {Columns}", string.Join(", ", added));
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task<List<string>> SyncEcomColumns(SqlConnection connection, EcomDbContext db, CancellationToken cancellationToken)
    {
        var added = new List<string>();
        var tables = db.Model.GetEntityTypes()
            .SelectMany(entity => entity.GetTableMappings())
            .Select(mapping => mapping.Table)
            .Distinct();

        foreach (var mapped in tables)
        {
            var table = FirstSafeName(mapped.Name);
            if (table == null)
            {
                _logger.LogWarning("Skipped a model table because its SQL name was blank.");
                continue;
            }
            if (!EcomTableName.IsMatch(table))
                throw new InvalidOperationException($"Refusing schema sync for '{table}'. Only tblEcom tables are allowed.");

            var columns = new List<EcomColumn>();
            foreach (var column in mapped.Columns)
            {
                var name = FirstSafeName(column.Name)
                    ?? column.PropertyMappings.Select(mapping => FirstSafeName(mapping.Property.Name)).FirstOrDefault(n => n != null);
                if (name == null)
                {
                    _logger.LogWarning("Skipped a blank column on {Table}.", table);
                    continue;
                }

                columns.Add(new EcomColumn(
                    name,
                    RequireType(column.StoreType),
                    column.IsNullable,
                    column.PropertyMappings.Any(mapping =>
                        mapping.Property.IsPrimaryKey() && mapping.Property.ValueGenerated == ValueGenerated.OnAdd)));
            }

            if (!await ObjectExists(connection, table, "U", cancellationToken))
            {
                await Execute(connection, BuildCreateTable(table, columns), cancellationToken);
                added.Add(table + " (table)");
                continue;
            }

            foreach (var column in columns)
            {
                if (await ColumnExists(connection, table, column.Name, cancellationToken))
                    continue;
                if (column.Identity)
                    throw new InvalidOperationException($"Cannot add identity column {table}.{column.Name} onto an existing table.");

                await Execute(connection, $"ALTER TABLE [dbo].[{table}] ADD [{column.Name}] {column.SqlType} NULL", cancellationToken);
                added.Add($"{table}.{column.Name}");
            }
        }

        return added;
    }

    private static string BuildCreateTable(string table, List<EcomColumn> columns)
    {
        var lines = columns.Select(column =>
        {
            if (column.Identity)
                return $"[{column.Name}] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_{table}] PRIMARY KEY";
            var nullability = column.Nullable ? "NULL" : "NOT NULL";
            return $"[{column.Name}] {column.SqlType} {nullability}";
        });
        return $"CREATE TABLE [dbo].[{table}] ({string.Join(", ", lines)})";
    }

    private static async Task Execute(SqlConnection connection, string sql, CancellationToken cancellationToken)
    {
        if (!Regex.IsMatch(sql, @"\b(tblEcom[A-Za-z0-9]+)\b") || Regex.IsMatch(sql, @"\b(tblInvoice|tblLabelledStock|tblCustomer|tblSKU|tblCategory|tblOrder|tblProducts)\b", RegexOptions.IgnoreCase))
            throw new InvalidOperationException("Blocked a schema statement that was not limited to a tblEcom table.");
        if (Regex.IsMatch(sql, @"\b(DROP|UPDATE|DELETE|TRUNCATE|INSERT)\b", RegexOptions.IgnoreCase))
            throw new InvalidOperationException("Blocked a schema statement that would remove or rewrite data.");

        await using var command = new SqlCommand(sql, connection) { CommandTimeout = 60 };
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string RequireType(string sqlType)
    {
        if (string.IsNullOrWhiteSpace(sqlType) || !Regex.IsMatch(sqlType, @"^[A-Za-z0-9(), ]+$"))
            throw new InvalidOperationException($"Unsafe SQL type '{sqlType}'.");
        return sqlType;
    }

    private static string FirstSafeName(string name)
    {
        return SqlName.IsMatch(name ?? "") ? name : null;
    }

    private static async Task<bool> ObjectExists(SqlConnection connection, string name, string type, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand("SELECT OBJECT_ID(@id, @type)", connection);
        command.Parameters.AddWithValue("@id", "dbo." + name);
        command.Parameters.AddWithValue("@type", type);
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result != null && result != DBNull.Value;
    }

    private static async Task<bool> ColumnExists(SqlConnection connection, string table, string column, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand("SELECT COL_LENGTH(@table, @column)", connection);
        command.Parameters.AddWithValue("@table", "dbo." + table);
        command.Parameters.AddWithValue("@column", column);
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result != null && result != DBNull.Value;
    }

    private static async Task<Dictionary<string, int>> ColumnCounts(SqlConnection connection, IEnumerable<string> tables, CancellationToken cancellationToken)
    {
        var counts = new Dictionary<string, int>();
        foreach (var table in tables)
        {
            await using var command = new SqlCommand(
                "SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(@table)", connection);
            command.Parameters.AddWithValue("@table", "dbo." + table);
            counts[table] = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
        }
        return counts;
    }

    internal static void EnsureScriptIsAdditive(string sql)
    {
        var withoutComments = Regex.Replace(sql, @"--.*?$", "", RegexOptions.Multiline);
        foreach (var word in ForbiddenInScript)
        {
            if (Regex.IsMatch(withoutComments, $@"\b{word}\b", RegexOptions.IgnoreCase))
                throw new InvalidOperationException($"E-com SQL was blocked because it contains {word}. Existing ERP tables must stay unchanged.");
        }
    }

    private sealed record EcomColumn(string Name, string SqlType, bool Nullable, bool Identity);
}
