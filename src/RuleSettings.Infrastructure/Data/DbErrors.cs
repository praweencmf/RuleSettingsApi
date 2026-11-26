using Oracle.ManagedDataAccess.Client;

namespace RuleSettings.Infrastructure.Data;

// Maps ClassLibrary1 / Oracle failures to application exceptions.
internal static class DbErrors
{
    public static Exception Translate(Exception ex)
    {
        for (var inner = ex; inner is not null; inner = inner.InnerException)
        {
            if (inner is OracleException oracle)
            {
                return oracle.Number switch
                {
                    1 => new DuplicateException("Identical data already exists."),
                    2292 => new ChildRecordsFoundException("The record is referenced by other records."),
                    _ => new DatabaseException(TrimMessage(oracle.Message), oracle.Number, oracle)
                };
            }
        }

        return ex;
    }

    private static string TrimMessage(string message)
    {
        var index = message.IndexOf("ORA-", StringComparison.Ordinal);
        return index >= 0 ? message[index..] : message;
    }
}
