using ClassLibrary1;
using System.Data;

namespace RuleSettings.Infrastructure.Data;

// Base for repositories. Repositories call ClassLibrary1 (DbMgr.ExecProc / DbMgr.ExecProcRetDataView with
// DbParInt32 / DbParVarChar2 parameters) directly, like the legacy DAL; this class only configures DbMgr,
// exposes the active unit-of-work DbTrans and converts a DataView into entities.
public abstract class DbRepository
{
    private readonly DbSession _session;

    protected DbRepository(DbSession session)
    {
        _session = session;
        session.EnsureConfigured();
    }

    // Non-null while a unit of work is running; writes then use DbTrans.ExecProcWithParameters instead of DbMgr.ExecProc.
    protected DbTrans? Transaction => _session.Transaction;

    protected static List<T> ToList<T>(DataView? view, Func<DbRow, T> map)
    {
        var list = new List<T>();
        if (view is null)
        {
            return list;
        }

        foreach (DataRowView row in view)
        {
            var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn column in view.Table!.Columns)
            {
                var value = row[column.ColumnName];
                values[column.ColumnName] = value is DBNull ? null : value;
            }

            list.Add(map(DbRow.FromValues(values)));
        }

        return list;
    }
}
