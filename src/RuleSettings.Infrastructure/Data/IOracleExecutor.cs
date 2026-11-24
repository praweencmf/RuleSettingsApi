using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace RuleSettings.Infrastructure.Data;

// Thin ADO.NET helper over the existing PL/SQL packages.
public interface IOracleExecutor
{
    Task ExecuteAsync(string procedure, params (string Name, object? Value)[] parameters);

    // Calls a procedure whose last parameter is the ref cursor "p_RecordSet".
    Task<List<T>> QueryAsync<T>(string procedure, Func<DbRow, T> map, params (string Name, object? Value)[] parameters);

    Task<int> NextValAsync(string sequence);
}
