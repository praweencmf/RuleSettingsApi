using Oracle.ManagedDataAccess.Client;

namespace RuleSettings.Infrastructure.Data;

// Maps ClassLibrary1 / Oracle failures to application exceptions.
public static class DbErrors
{
    /// <summary>Identifies only the menu-item module foreign-key violation. Author: Praween Kumar.</summary>
    public static bool IsMenuModuleForeignKey(int number, string message) =>
        number == 2291 &&
        message.Contains("(RTT_ADMIN.FK_SMI_MODULES_ID)", StringComparison.OrdinalIgnoreCase);

    /// <summary>Finds a menu-item module foreign-key violation in wrapped Oracle exceptions. Author: Praween Kumar.</summary>
    public static bool IsMenuModuleForeignKey(Exception exception)
    {
        for (var inner = exception; inner is not null; inner = inner.InnerException)
            if (inner is OracleException oracle && IsMenuModuleForeignKey(oracle.Number, oracle.Message))
                return true;
        return false;
    }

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
