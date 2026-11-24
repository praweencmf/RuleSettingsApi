namespace RuleSettings.Application.Common.Exceptions;

// Unclassified database failure; ErrorNumber carries the ORA-xxxxx code when available.
public class DatabaseException : Exception
{
    public DatabaseException(string message, int errorNumber = 0, Exception? inner = null) : base(message, inner)
    {
        ErrorNumber = errorNumber;
    }

    public int ErrorNumber { get; }
}
