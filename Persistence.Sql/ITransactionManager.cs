using Microsoft.EntityFrameworkCore.Storage;
using Persistence.Sql.EntityFramework;

namespace Persistence.Sql
{
    public interface ITransactionManager
    {
        bool HasActiveTransaction { get; }

        IDbContextTransaction? CurrentTransaction { get; }

        Task<OpenResearchContext> GetContext();

        Task<IDbContextTransaction> BeginTransactionAsync();

        Task CommitTransactionAsync();

        Task RollbackTransactionAsync();
    }
}
