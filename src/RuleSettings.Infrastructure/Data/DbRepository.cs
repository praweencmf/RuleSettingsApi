using ClassLibrary1;
using System.Data;

namespace RuleSettings.Infrastructure.Data;

// ExecProcAsync = DbMgr.ExecProc (DbTrans.ExecProcWithParameters inside a transaction);
// ExecProcRetDataViewAsync = DbMgr.ExecProcRetDataView; NextValAsync = DbMgr.ExecQueryRetDataView.
// Base for repositories: calls the same PL/SQL packages as the legacy DAL through ClassLibrary1
// (DbMgr / DbTrans with DbParInt32 / DbParVarChar2 parameters). The library is synchronous.
public abstract class DbRepository
{
    private readonly DbSession _session;

    protected DbRepository(DbSession session)
    {
        _session = session;
    }

    protected Task ExecProcAsync(string procedure, params DbPar[] parameters)
    {
        _session.EnsureConfigured();
        try
        {
            var pars = parameters.ToList();
            if (_session.Transaction is { } transaction)
            {
                transaction.ExecProcWithParameters(procedure, pars);
            }
            else
            {
                DbMgr.ExecProc(procedure, pars);
            }

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            throw DbErrors.Translate(ex);
        }
    }

    // The procedure's ref cursor "p_RecordSet" is added by DbMgr.
    protected Task<List<T>> ExecProcRetDataViewAsync<T>(string procedure, Func<DbRow, T> map, params DbPar[] parameters)
    {
        _session.EnsureConfigured();
        try
        {
            var pars = parameters.ToList();
            var view = _session.Transaction is { } transaction
                ? transaction.ExecProcWithParsRetDataView(procedure, pars)
                : DbMgr.ExecProcRetDataView(procedure, pars);
            return Task.FromResult(view.Cast<DataRowView>().Select(row => map(ToRow(row))).ToList());
        }
        catch (Exception ex)
        {
            throw DbErrors.Translate(ex);
        }
    }

    protected Task<int> NextValAsync(string sequence)
    {
        _session.EnsureConfigured();
        try
        {
            var view = DbMgr.ExecQueryRetDataView($"SELECT {sequence}.NEXTVAL AS NEXT_ID FROM DUAL");
            return Task.FromResult(Convert.ToInt32(view[0][0]));
        }
        catch (Exception ex)
        {
            throw DbErrors.Translate(ex);
        }
    }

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
}
