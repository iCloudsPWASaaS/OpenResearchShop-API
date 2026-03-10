using Common;
using Common.DataTransferObjects;
using OpenResearch.Api.Models.Inputs;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class WalletWorkflow : WorkflowBase<JournalEntry>
    {
        private readonly IJournalEntryRepository _journalEntryRepository;
        private readonly IWalletRepository _walletRepository;

        public WalletWorkflow(
            IJournalEntryRepository journalEntryRepository,
            IWalletRepository walletRepository
        )
        {
            _journalEntryRepository = journalEntryRepository ?? throw new ArgumentNullException(nameof(journalEntryRepository));
            _walletRepository = walletRepository ?? throw new ArgumentNullException(nameof(walletRepository));
        }

        public async Task<(JournalEntry deposit, JournalEntry credit)> CreateJournalEntriesAsync(
            FundTransferInputModel inputModel, 
            string actionType, 
            params string[] formatStringValues
        )
        {
            var description = string.Format(Constants.ActionTypeFormatStrings[actionType], formatStringValues);
            var systemWalletId = await _walletRepository.GetSystemWalletId();
            var transactionKey = Guid.NewGuid();

            var debit = await _journalEntryRepository.CreateJournalEntryAsync(
                actionType,
                description,
                inputModel.Amount,
                0,
                transactionKey,
                inputModel.UserId,
                inputModel.FromWalletId == Guid.Empty ? systemWalletId : inputModel.FromWalletId
            );

            var credit = await _journalEntryRepository.CreateJournalEntryAsync(
                actionType,
                description,
                0,
                inputModel.Amount,
                transactionKey,
                inputModel.UserId,
                inputModel.ToWalletId == Guid.Empty ? systemWalletId : inputModel.ToWalletId
            );

            return (debit, credit);
        }
    }
}
