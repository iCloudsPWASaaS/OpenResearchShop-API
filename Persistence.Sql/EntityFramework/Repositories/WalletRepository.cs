using Common.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class WalletRepository : IWalletRepository
    {
        private readonly ITransactionManager _transactionManager;

        public WalletRepository(
            ITransactionManager transactionManager
        )
        {
            _transactionManager = transactionManager;
        }

        public async Task<Wallet> CreateWalletAsync(
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var walletDataEntity = new WalletDataEntity
            {
                CreatedAt = DateTime.UtcNow,
            };

            await openResearchContext.Wallets.AddAsync(walletDataEntity);
            await openResearchContext.SaveChangesAsync();

            return walletDataEntity.ToCommonType();
        }

        public async Task<Guid> GetSystemWalletId()
        {
            var openResearchContext = await _transactionManager.GetContext();

            var systemUser = await openResearchContext.Users.FirstAsync(u => u.Id == Guid.Empty);

            return systemUser.WalletId;
        }
    }
}
