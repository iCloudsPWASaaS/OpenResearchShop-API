using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class JournalEntryRepository : IJournalEntryRepository
    {
        private readonly ITransactionManager _transactionManager;
        
        public JournalEntryRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<JournalEntry> CreateJournalEntryAsync(
            string actionType,
            string description,
            decimal debitamount,
            decimal creditAmount,
            Guid transactionKey,
            Guid userId,
            Guid walletId
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var journalEntryDataEntity = new JournalEntryDataEntity
            {
                ActionType = actionType,
                Description = description,
                DebitAmount = debitamount,
                CreditAmount = creditAmount,
                TransactionKey = transactionKey,
                UserId = userId,
                WalletId = walletId
            };

            await openResearchContext.JournalEntries.AddAsync(journalEntryDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(journalEntryDataEntity.Id);
        }

        public Task<JournalEntry> GetJournalEntryByIdAsync(Guid journalEntryId)
        {
            return GetById(journalEntryId);
        }

        public async Task<IEnumerable<JournalEntry>> GetJournalEntriesAsync(
            bool includeDeleted = false,
            Guid? userId = null,
            Guid? walletId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var journalEntries = await openResearchContext.JournalEntries
             
                .Where(x => (includeDeleted || !x.IsDeleted) &&
                            (userId == null || x.UserId == userId) &&
                            (walletId == null || x.WalletId == walletId))
                .Select(JournalEntryDataEntity.Projection)
                .ToListAsync();

            return journalEntries;
        }

        private async Task<JournalEntry> GetById(Guid journalEntryId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var journalEntry = await openResearchContext.JournalEntries
                .Where(x => !x.IsDeleted)
                .SingleOrDefaultAsync(x => x.Id == journalEntryId);

            if (journalEntry == null)
            {
                throw new NotFoundException($"{nameof(journalEntry)} with ID '{journalEntryId}' not found");
            }

            return journalEntry.ToCommonType();
        }
    }
}