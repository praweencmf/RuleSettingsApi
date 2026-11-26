using ClassLibrary1;
using Microsoft.Extensions.Configuration;

namespace RuleSettings.Infrastructure.Data;

// Per-request unit of work over ClassLibrary1: configures DbMgr once and owns the optional DbTrans.
public sealed class DbSession : IUnitOfWork
{
    private static readonly object ConfigLock = new();
    private static bool _configured;

    private readonly Lazy<string> _connectionString;

    public DbSession(Func<string> connectionStringFactory)
    {
        _connectionString = new Lazy<string>(connectionStringFactory);
    }

    // Set while ExecuteInTransactionAsync is running; repositories then use it instead of DbMgr.
    public DbTrans? Transaction { get; private set; }

    public void EnsureConfigured()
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

    public async Task ExecuteInTransactionAsync(Func<Task> work)
    {
        if (Transaction is not null)
        {
            await work();
            return;
        }

        EnsureConfigured();
        using var transaction = new DbTrans();
        Transaction = transaction;
        try
        {
            await work();
            transaction.Commit();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            throw DbErrors.Translate(ex);
        }
        finally
        {
            Transaction = null;
        }
    }
}
