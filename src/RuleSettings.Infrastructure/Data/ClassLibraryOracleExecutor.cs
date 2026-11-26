using ClassLibrary1;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace RuleSettings.Infrastructure.Data;

// IOracleExecutor backed by the shared ClassLibrary1 (DbMgr/DbTrans), as the legacy DAL did.
// The library is synchronous, so calls complete synchronously and return finished tasks.
public sealed class ClassLibraryOracleExecutor : IOracleExecutor, IUnitOfWork
{
    private static readonly object ConfigLock = new();
    private static bool _configured;

    private readonly Lazy<string> _connectionString;
    private DbTrans? _transaction;

    public ClassLibraryOracleExecutor(Func<string> connectionStringFactory)
    {
        _connectionString = new Lazy<string>(connectionStringFactory);
    }

    public Task ExecuteAsync(string procedure, params (string Name, object? Value)[] parameters) =>
        Run(() =>
        {
            var pars = ToParameters(parameters);
            if (_transaction is not null)
            {
                _transaction.ExecProcWithParameters(procedure, pars);
            }
            else
            {
                DbMgr.ExecProc(procedure, pars);
            }

            return 0;
        });

    public Task<List<T>> QueryAsync<T>(string procedure, Func<DbRow, T> map, params (string Name, object? Value)[] parameters) =>
        Run(() =>
        {
            var pars = ToParameters(parameters);
            var view = _transaction is not null
                ? _transaction.ExecProcWithParsRetDataView(procedure, pars)
                : DbMgr.ExecProcRetDataView(procedure, pars);
            return view.Cast<DataRowView>().Select(r => map(ToRow(r))).ToList();
        });

    public Task<int> NextValAsync(string sequence) =>
        Run(() => Convert.ToInt32(DbMgr.ExecQueryRetDataView($"SELECT {sequence}.NEXTVAL AS NEXT_ID FROM DUAL")[0][0]));

    public async Task ExecuteInTransactionAsync(Func<Task> work)
    {
        if (_transaction is not null)
        {
            await work();
            return;
        }

        EnsureConfigured();
        using var transaction = new DbTrans();
        _transaction = transaction;
        try
        {
            await work();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
        finally
        {
            _transaction = null;
        }
    }

    private Task<T> Run<T>(Func<T> action)
    {
        EnsureConfigured();
        try
        {
            return Task.FromResult(action());
        }
        catch (Exception ex)
        {
            throw Unwrap(ex);
        }
    }

    private void EnsureConfigured()
    {
        if (_configured)
        {
            return;
        }

        lock (ConfigLock)
        {
            if (_configured)
            {
                return;
            }

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Default"] = _connectionString.Value })
                .Build();
            DbMgr.SetConfiguration(configuration);
            _configured = true;
        }
    }

    private static List<DbPar> ToParameters((string Name, object? Value)[] parameters) =>
        parameters.Select(p => p.Value switch
        {
            null => (DbPar)new DbParVarChar2(p.Name, null!),
            int i => new DbParInt32(p.Name, i),
            long l => new DbParDecimal(p.Name, l),
            decimal d => new DbParDecimal(p.Name, d),
            string s => new DbParVarChar2(p.Name, s),
            var other => new DbParVarChar2(p.Name, Convert.ToString(other, System.Globalization.CultureInfo.InvariantCulture)!)
        }).ToList();

    private static DbRow ToRow(DataRowView row)
    {
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        foreach (DataColumn column in row.Row.Table.Columns)
        {
            var value = row[column.ColumnName];
            values[column.ColumnName] = value is DBNull ? null : value;
        }

        return DbRow.FromValues(values);
    }

    private static Exception Unwrap(Exception ex)
    {
        for (var inner = ex; inner is not null; inner = inner.InnerException)
        {
            if (inner is OracleException oracle)
            {
                return OracleExecutor.Translate(oracle);
            }
        }

        return ex;
    }
}
