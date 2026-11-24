namespace RuleSettings.Application.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string entity, object key) : base($"{entity} '{key}' was not found.") { }
}

public class DuplicateException : Exception
{
    public DuplicateException(string message) : base(message) { }
}

public class ChildRecordsFoundException : Exception
{
    public ChildRecordsFoundException(string message) : base(message) { }
}

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}

// Unclassified database failure; ErrorNumber carries the ORA-xxxxx code when available.
public class DatabaseException : Exception
{
    public DatabaseException(string message, int errorNumber = 0, Exception? inner = null) : base(message, inner)
    {
        ErrorNumber = errorNumber;
    }

    public int ErrorNumber { get; }
}
