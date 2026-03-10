using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Persistence.Sql.EntityFramework;

namespace Persistence.Sql
{
    public class TransactionManager : ITransactionManager
    {
        private readonly IDbContextFactory<OpenResearchContext> _dbContextFactory;
        private OpenResearchContext? _currentContext;
        private IDbContextTransaction? _currentTransaction;

        public TransactionManager(IDbContextFactory<OpenResearchContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public bool HasActiveTransaction => _currentTransaction != null;

        public IDbContextTransaction? CurrentTransaction => _currentTransaction;

        public async Task<OpenResearchContext> GetContext()
        {
            if (_currentContext == null)
            {
                _currentContext = await _dbContextFactory.CreateDbContextAsync();
            }

            if (_currentTransaction != null)
            {
                _currentContext.Database.UseTransaction(_currentTransaction.GetDbTransaction());
            }

            return _currentContext;
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            if (_currentTransaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }

            await GetContext();
            _currentTransaction = await _currentContext!.Database.BeginTransactionAsync();

            return _currentTransaction;
        }

        public async Task CommitTransactionAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.CommitAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.RollbackAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }
}
