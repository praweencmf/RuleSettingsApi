namespace RuleSettings.Application.Common.Exceptions;

public class ChildRecordsFoundException : Exception
{
    public ChildRecordsFoundException(string message) : base(message) { }
}
