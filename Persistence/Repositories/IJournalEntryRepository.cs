using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IJournalEntryRepository
    {
        public Task<JournalEntry> CreateJournalEntryAsync(
            string actionType,
            string description,
            decimal debitamount,
            decimal creditAmount,
            Guid transactionKey,
            Guid userId,
            Guid walletId
        );

        public Task<IEnumerable<JournalEntry>> GetJournalEntriesAsync(
            bool includeDeleted,
            Guid? userId = null,
            Guid? walletId = null
        );
    }
}
