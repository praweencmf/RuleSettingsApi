namespace RuleSettings.Application.Common.Abstractions;

public interface IUnitOfWork
{
    // Runs the work in a single database transaction (commit on success, rollback on failure).
    Task ExecuteInTransactionAsync(Func<Task> work);
}
