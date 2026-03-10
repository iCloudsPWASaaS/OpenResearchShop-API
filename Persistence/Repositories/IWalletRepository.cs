using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IWalletRepository
    {
        public Task<Wallet> CreateWalletAsync();
        
        public Task<Guid> GetSystemWalletId();
    }
}