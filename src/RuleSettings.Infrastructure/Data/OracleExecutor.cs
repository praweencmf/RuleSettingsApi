using System.Data;
using Oracle.ManagedDataAccess.Client;
using RuleSettings.Application.Abstractions;
using RuleSettings.Application.Exceptions;

namespace RuleSettings.Infrastructure.Data;

// Thin ADO.NET helper over the existing PL/SQL packages.
public interface IOracleExecutor
{
    Task ExecuteAsync(string procedure, params (string Name, object? Value)[] parameters);

    // Calls a procedure whose last parameter is the ref cursor "p_RecordSet".
    Task<List<T>> QueryAsync<T>(string procedure, Func<DbRow, T> map, params (string Name, object? Value)[] parameters);

    Task<int> NextValAsync(string sequence);
}

public sealed class OracleExecutor : IOracleExecutor, IUnitOfWork
{
    private const string CursorName = "p_RecordSet";

    private readonly Lazy<string> _connectionString;
    private OracleConnection? _connection;

    public OracleExecutor(Func<string> connectionStringFactory)
    {
        _connectionString = new Lazy<string>(connectionStringFactory);
    }

    public Task ExecuteAsync(string procedure, params (string Name, object? Value)[] parameters) =>
        RunAsync(async connection =>
        {
            using var command = CreateCommand(connection, procedure, parameters);
            return await command.ExecuteNonQueryAsync();
        });

    public Task<List<T>> QueryAsync<T>(string procedure, Func<DbRow, T> map, params (string Name, object? Value)[] parameters) =>
        RunAsync(async connection =>
        {
            using var command = CreateCommand(connection, procedure, parameters);
            command.Parameters.Add(new OracleParameter(CursorName, OracleDbType.RefCursor, ParameterDirection.Output));
            using var reader = await command.ExecuteReaderAsync();
            var rows = new List<T>();
            while (await reader.ReadAsync())
            {
                rows.Add(map(DbRow.From(reader)));
            }

            return rows;
        });

    public Task<int> NextValAsync(string sequence) =>
        RunAsync(async connection =>
        {
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT {sequence}.NEXTVAL FROM DUAL";
            return Convert.ToInt32(await command.ExecuteScalarAsync());
        });

    public async Task ExecuteInTransactionAsync(Func<Task> work)
    {
        if (_connection is not null)
        {
            await work();
            return;
        }

        await using var connection = new OracleConnection(_connectionString.Value);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        _connection = connection;
        try
        {
            await work();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
        finally
        {
            _connection = null;
        }
    }

    private static OracleCommand CreateCommand(OracleConnection connection, string procedure, (string Name, object? Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandType = CommandType.StoredProcedure;
        command.CommandText = procedure;
        foreach (var (name, value) in parameters)
        {
            command.Parameters.Add(new OracleParameter(name, value ?? DBNull.Value));
        }

        return command;
    }

    private async Task<T> RunAsync<T>(Func<OracleConnection, Task<T>> action)
    {
        try
        {
            if (_connection is not null)
            {
                return await action(_connection);
            }

            await using var connection = new OracleConnection(_connectionString.Value);
            await connection.OpenAsync();
            return await action(connection);
        }
        catch (OracleException ex)
        {
            throw Translate(ex);
        }
    }

    internal static Exception Translate(OracleException ex) => ex.Number switch
    {
        1 => new DuplicateException("Identical data already exists."),
        2292 => new ChildRecordsFoundException("The record is referenced by other records."),
        _ => new DatabaseException(TrimMessage(ex.Message), ex.Number, ex)
    };

    private static string TrimMessage(string message)
    {
        var index = message.IndexOf("ORA-", StringComparison.Ordinal);
        return index >= 0 ? message[index..] : message;
    }
}
