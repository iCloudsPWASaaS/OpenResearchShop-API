using Common;
using Common.DataTransferObjects;
using Common.Enums;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Security;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;
using Persistence.Sql;

namespace OpenResearch.Api.Services
{
    public class ProposalService : IProposalService
    {
        private readonly ITransactionManager _transactionManager;
        private readonly EncryptionHandler _encryptionHandler;
        private readonly NotificationWorkflow _notificationWorkflow;
        private readonly ProjectWorkflow _projectWorkflow;
        private readonly ProposalWorkflow _proposalWorkflow;
        private readonly TokenWorkflow _tokenWorkflow;
        private readonly UserWorkflow _userWorkflow;
        private readonly WalletWorkflow _walletWorkflow;

        public ProposalService(
            ITransactionManager transactionManager,
            EncryptionHandler encryptionHandler,
            NotificationWorkflow notificationWorkflow,
            ProjectWorkflow projectWorkflow,
            ProposalWorkflow proposalWorkflow,
            TokenWorkflow tokenWorkflow,
            UserWorkflow userWorkflow,
            WalletWorkflow walletWorkflow
        )
        {
            _transactionManager = transactionManager ?? throw new ArgumentNullException(nameof(transactionManager));
            _encryptionHandler = encryptionHandler ?? throw new ArgumentNullException(nameof(encryptionHandler));
            _notificationWorkflow = notificationWorkflow ?? throw new ArgumentNullException(nameof(notificationWorkflow));
            _projectWorkflow = projectWorkflow ?? throw new ArgumentNullException(nameof(projectWorkflow));
            _proposalWorkflow = proposalWorkflow ?? throw new ArgumentNullException(nameof(proposalWorkflow));
            _tokenWorkflow = tokenWorkflow ?? throw new ArgumentNullException(nameof(tokenWorkflow));
            _userWorkflow = userWorkflow ?? throw new ArgumentNullException(nameof(userWorkflow));
            _walletWorkflow = walletWorkflow ?? throw new ArgumentNullException(nameof(walletWorkflow));
        }

        public async Task<ProposalModel> CreateProposalAsync(ProposalInputModel proposalModel, Guid userId)
        {
            var project = await _projectWorkflow.GetProjectByIdAsync(proposalModel.ProjectId);
            if (project == null)
            {
                throw new InvalidOperationException($"{nameof(Project)} with ID '{proposalModel.ProjectId}' does not exist");
            }

            var proposal = await _proposalWorkflow.UpsertProposalAsync(proposalModel, userId);
            return new ProposalModel(proposal, []);
        }

        public async Task<ProposalModel> GetProposalByIdAsync(Guid proposalId)
        {
            var proposal = await _proposalWorkflow.GetProposalByIdAsync(proposalId);
            var funders = await _proposalWorkflow.GetProposalFundersByProposalWalletIdAsync(proposal.WalletId);
            return new ProposalModel(proposal, funders);
        }

        public async Task<ProposalModel> GetProposalByProjectIdAsync(Guid projectId)
        {
            var proposal = await _proposalWorkflow.GetProposalByProjectIdAsync(projectId);
            var funders = await _proposalWorkflow.GetProposalFundersByProposalWalletIdAsync(proposal.WalletId);
            return new ProposalModel(proposal, funders);
        }

        public async Task<PagedItems<ProposalModel>> GetProposalsPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
        )
        {
            var proposals = await _proposalWorkflow.GetProposalsPagedAsync(pageNumber, pageSize, searchText, projectId, userId);
            return GetPagedModelItems(proposals);
        }

        public async Task<IEnumerable<JournalEntryModel>> FundProposalAsync(FundTransferInputModel fundTransferModel)
        {
            try
            {
                await _transactionManager.BeginTransactionAsync();

                if (!fundTransferModel.ProposalId.HasValue)
                {
                    throw new ArgumentNullException($"{nameof(Proposal)} ID is required to fund a proposal");
                }

                var proposal = await _proposalWorkflow.GetProposalByIdAsync(fundTransferModel.ProposalId.Value);
                if (proposal.Project == null)
                {
                    throw new InvalidOperationException($"{nameof(Proposal)} with ID '{proposal.Id}' has no associated project");
                }

                if (proposal.User?.Id == null)
                {
                    throw new InvalidOperationException($"{nameof(Proposal)} with ID '{proposal.Id}' has no associated user");
                }

                var amountAsCurrency = fundTransferModel.Amount.ToString("C2");
                var userCanPay = await _userWorkflow.UserHasAmountAvailable(fundTransferModel.UserId, fundTransferModel.Amount);
                if (!userCanPay)
                {
                    throw new InvalidOperationException(
                        $"{nameof(User)} with ID '{fundTransferModel.UserId}' does not have enough money " +
                        $"to fund {nameof(Proposal)} '{proposal.Id}' for {amountAsCurrency}");
                }

                var existingFunds = proposal.Wallet?.JournalEntries.Sum(je => je.CreditAmount);
                if (fundTransferModel.Amount > proposal.Budget - existingFunds)
                {
                    throw new InvalidOperationException($"Adding {amountAsCurrency} to {nameof(Proposal)} with ID '{proposal.Id}' would over-fund it");
                }

                var (debit, credit) = await _walletWorkflow.CreateJournalEntriesAsync(
                    fundTransferModel,
                    Constants.JournalEntryFundProposal,
                    proposal.Title,
                    fundTransferModel.Amount.ToString("C2")
                );

                var tokens = new List<TokenInputModel>
                {
                    TokenInputModel.CreateIpTokenInputModel(fundTransferModel.UserId, TokenTypeEnum.IP, proposal.Project.Id),
                };
                await _tokenWorkflow.MintTokensAsync(tokens);

                if (proposal.Budget - existingFunds - fundTransferModel.Amount == 0)
                {
                    await _notificationWorkflow.CreateNotificationAsync(
                        "Your project is fully funded!",
                        $"/project/{proposal.Project.Id}",
                        proposal.User.Id
                    );
                }

                await _transactionManager.CommitTransactionAsync();

                return [new JournalEntryModel(debit), new JournalEntryModel(credit)];
            }
            catch
            {
                await _transactionManager.RollbackTransactionAsync();

                return [];
            }
        }

        public async Task<ProposalModel> UpdateProposalAsync(ProposalInputModel proposalModel)
        {
            var proposal = await _proposalWorkflow.UpsertProposalAsync(proposalModel);
            return new ProposalModel(proposal, []);
        }

        private PagedItems<ProposalModel> GetPagedModelItems(PagedItems<Proposal> pagedItems)
        {
            return new PagedItems<ProposalModel>(
                pagedItems.Items.Select(x => new ProposalModel(x, [])),
                pagedItems.PageNumber,
                pagedItems.PageSize,
                pagedItems.TotalItems);
        }
    }
}
