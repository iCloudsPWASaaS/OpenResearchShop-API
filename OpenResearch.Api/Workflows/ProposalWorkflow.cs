using Common;
using Common.DataTransferObjects;
using OpenResearch.Api.Models.Inputs;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class ProposalWorkflow : WorkflowBase<Proposal>
    {
        private readonly IJournalEntryRepository _journalEntryRepository;
        private readonly IProposalRepository _proposalRepository;
        private readonly IUserRepository _userRepository;
        private readonly IWalletRepository _walletRepository;

        public ProposalWorkflow(
            IJournalEntryRepository journalEntryRepository,
            IProposalRepository proposalRepository,
            IUserRepository userRepository,
            IWalletRepository walletRepository
        )
        {
            _journalEntryRepository = journalEntryRepository ?? throw new ArgumentNullException(nameof(journalEntryRepository));
            _proposalRepository = proposalRepository ?? throw new ArgumentNullException(nameof(proposalRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _walletRepository = walletRepository ?? throw new ArgumentNullException(nameof(walletRepository));
        }

        public async Task<Proposal> UpsertProposalAsync(ProposalInputModel proposalModel, Guid? userId = null)
        {
            Wallet? wallet = null;

            if (!proposalModel.ProposalId.HasValue)
            {
                wallet = await _walletRepository.CreateWalletAsync();
            }

            var proposal = await _proposalRepository.UpsertProposalAsync(
                proposalModel.ProposalId,
                proposalModel.Title,
                proposalModel.Summary,
                proposalModel.Introduction,
                proposalModel.LiteratureReview,
                proposalModel.AimsAndObjectives,
                proposalModel.ResearchDesignAndMethods,
                proposalModel.EthicalConsiderations,
                proposalModel.Budget,
                proposalModel.ProjectId!,
                userId,
                wallet?.Id
            );

            return await _proposalRepository.GetProposalByIdAsync(proposal.Id);
        }

        public async Task<Proposal> GetProposalByIdAsync(Guid proposalId)
        {
            var proposal = await _proposalRepository.GetProposalByIdAsync(proposalId);
            return proposal;
        }

        public async Task<Proposal> GetProposalByProjectIdAsync(Guid proposalId)
        {
            var proposal = await _proposalRepository.GetProposalByProjectIdAsync(proposalId);
            return proposal;
        }

        public async Task<bool> ProposalHasAmountAvailable(Guid proposalId, decimal amount)
        {
            var proposal = await _proposalRepository.GetProposalByIdAsync(proposalId, includeWallet: true);
            if (proposal.Wallet == null)
            {
                throw new Exception($"{nameof(Proposal)} with ID '{proposal}' has no wallet");
            }

            var credit = proposal.Wallet.JournalEntries.Sum(je => je.CreditAmount);
            var debit = proposal.Wallet.JournalEntries.Sum(je => je.DebitAmount);
            var balance = credit - debit;

            return balance >= amount;
        }

        public async Task<PagedItems<Proposal>> GetProposalsPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
        )
        {
            var proposals = await _proposalRepository.GetProposalsAsync(false, searchText, projectId, userId);
            return GetPagedItems(proposals, pageNumber, pageSize);
        }

        public async Task<IEnumerable<Funder>> GetProposalFundersByProposalWalletIdAsync(Guid proposalWalletId)
        {
            var journalEntries = await _journalEntryRepository.GetJournalEntriesAsync(false, walletId: proposalWalletId);
            var funderUserIds = journalEntries
                .Where(je => je.CreditAmount > 0)
                .Select(je => je.UserId)
                .Distinct();

            var funders = await _userRepository.GetUsersByIdsAsync(funderUserIds);

            return funders.Select(user => new Funder(
                user,
                journalEntries.Where(je => je.UserId == user.Id)
            ));
        }
    }
}
