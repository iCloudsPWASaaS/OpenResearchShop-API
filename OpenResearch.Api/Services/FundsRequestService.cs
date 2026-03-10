using Common;
using Common.DataTransferObjects;
using Common.Enums;
using Common.Exceptions;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;
using Persistence.Sql;

namespace OpenResearch.Api.Services
{
    public class FundsRequestService : IFundsRequestService
    {
        private readonly ITransactionManager _transactionManager;
        private readonly FundsRequestWorkflow _fundsRequestWorkflow;
        private readonly NotificationWorkflow _notificationWorkflow;
        private readonly ProposalWorkflow _proposalWorkflow;
        private readonly UserWorkflow _userWorkflow;
        private readonly WalletWorkflow _walletWorkflow;


        public FundsRequestService(
            ITransactionManager transactionManager,
            FundsRequestWorkflow fundsRequestWorkflow,
            NotificationWorkflow notificationWorkflow,
            ProposalWorkflow proposalWorkflow,
            UserWorkflow userWorkflow,
            WalletWorkflow walletWorkflow
        )
        {
            _transactionManager = transactionManager ?? throw new ArgumentNullException(nameof(transactionManager));
            _fundsRequestWorkflow = fundsRequestWorkflow ?? throw new ArgumentNullException(nameof(fundsRequestWorkflow));
            _notificationWorkflow = notificationWorkflow ?? throw new ArgumentNullException(nameof(notificationWorkflow));
            _proposalWorkflow = proposalWorkflow ?? throw new ArgumentNullException(nameof(proposalWorkflow));
            _userWorkflow = userWorkflow ?? throw new ArgumentNullException(nameof(userWorkflow));
            _walletWorkflow = walletWorkflow ?? throw new ArgumentNullException(nameof(walletWorkflow));
        }

        public async Task<FundsRequestModel> CreateFundsRequestAsync(FundsRequestInputModel fundsRequestModel, Guid userId)
        {
            if (fundsRequestModel.AmountRequested <= 0)
            {
                throw new InvalidOperationException($"{nameof(FundsRequest)} amount requested must be greater than 0.");
            }

            var proposal = await _proposalWorkflow.GetProposalByIdAsync(fundsRequestModel.ProposalId);
            if (proposal == null)
            {
                throw new InvalidOperationException($"{nameof(Proposal)} with ID '{fundsRequestModel.ProposalId}' does not exist");
            }

            if (proposal.Project == null)
            {
                throw new InvalidOperationException($"{nameof(Proposal)} with ID '{fundsRequestModel.ProposalId}' does not have a {nameof(Project)} associated with it");
            }

            var fundsRequest = await _fundsRequestWorkflow.CreateFundsRequestAsync(fundsRequestModel, userId);

            var funders = await _proposalWorkflow.GetProposalFundersByProposalWalletIdAsync(proposal.WalletId);
            var funderUserIds = funders.Select(f => f.User!.Id).Except([userId]);

            await _notificationWorkflow.CreateNotificationsAsync(
                "A project you funded has had a new funding request added.",
                $"/project/{proposal.Project.Id}",
                funderUserIds
            );

            return new FundsRequestModel(fundsRequest);
        }

        public async Task<IEnumerable<FundsRequestModel>> GetFundsRequestsAsync(
            Guid? proposalId = null,
            Guid? userId = null
        )
        {
            var fundsRequests = await _fundsRequestWorkflow.GetFundsRequestsAsync(proposalId, userId);

            return fundsRequests.Select(rfr => new FundsRequestModel(rfr));
        }

        public async Task ReviewFundsRequestAsync(UserModel userModel, FundsRequestReviewInputModel fundsRequestReviewModel)
        {
            var fundsRequest = await _fundsRequestWorkflow.GetFundsRequestByIdAsync(fundsRequestReviewModel.FundsRequestId);
            if (fundsRequest == null)
            {
                throw new NotFoundException($"{nameof(FundsRequest)} not found");
            }

            if (fundsRequest?.Proposal?.Id is null)
            {
                throw new InvalidOperationException($"{nameof(FundsRequest)} with ID '{fundsRequest!.Id}' has no {nameof(Proposal)} attached.");
            }

            if (fundsRequest?.User?.Id is null)
            {
                throw new InvalidOperationException($"{nameof(FundsRequest)} with ID '{fundsRequest!.Id}' has no {nameof(User)} attached.");
            }

            await _transactionManager.BeginTransactionAsync();

            try
            {
                if (fundsRequestReviewModel.ReleaseWithoutRequirements)
                {
                    await _fundsRequestWorkflow.CompleteFundsRequestAsync(fundsRequest, userModel.Id, true);
                }
                else
                {
                    var fundingRequestUpdated = false;
                    if (fundsRequestReviewModel.Media != null && fundsRequestReviewModel.Media.Any())
                    {
                        await _fundsRequestWorkflow.UpsertMediaAsync(fundsRequest.Id, fundsRequestReviewModel.Id, userModel.Id, fundsRequestReviewModel.Media);
                        fundingRequestUpdated = true;
                    }

                    if (fundsRequestReviewModel.Requirements != null && fundsRequestReviewModel.Requirements.Any())
                    {
                        await _fundsRequestWorkflow.UpsertRequirementsAsync(fundsRequest.Id, fundsRequestReviewModel.Id, userModel.Id, fundsRequestReviewModel.Requirements);
                        fundingRequestUpdated = true;
                    }

                    if (fundingRequestUpdated)
                    {
                        await _notificationWorkflow.CreateNotificationAsync(
                            "A funding request you created has been updated.",
                            $"/proposal/{fundsRequest.Proposal.Id}/funding/",
                            fundsRequest.User.Id
                        );
                    }

                    if (fundsRequestReviewModel.Requirements != null && fundsRequestReviewModel.Requirements.All(r => r.IsMet))
                    {
                        if (fundsRequestReviewModel.Id == null)
                        {
                            throw new InvalidOperationException($"Cannot release funds from a {nameof(FundsRequestReview)} with no ID.");
                        }

                        if (fundsRequest.Review == null)
                        {
                            throw new InvalidOperationException($"The {nameof(FundsRequest)} with ID '{fundsRequest.Id}' has no review. Funds cannot be released.");
                        }

                        var wasComplete = fundsRequest.Review.IsComplete;
                        Console.WriteLine($"All requirements met, completing funds request {fundsRequest.Id}");
                        await _fundsRequestWorkflow.CompleteFundsRequestAsync(
                            fundsRequest,
                            userModel.Id,
                            false,
                            fundsRequestReviewModel.Id
                        );

                        if (!wasComplete)
                        {
                            await TransferFunds(fundsRequest);
                        }
                    }
                }

                await _transactionManager.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _transactionManager.RollbackTransactionAsync();
                throw new InvalidOperationException($"{nameof(FundsRequest)} could not be reviewed", ex);
            }
        }

        public async Task<FundsRequestModel> UpdateFundsRequestAsync(
            Guid fundsRequestId,
            FundsRequestInputModel fundsRequestModel
        )
        {
            var fundsRequest = await _fundsRequestWorkflow.UpdateFundsRequestAsync(fundsRequestId, fundsRequestModel);
            return new FundsRequestModel(fundsRequest);
        }

        public async Task<bool> UserCanInteractWithFundingRequests(Guid userId, Guid proposalId)
        {
            var proposal = await _proposalWorkflow.GetProposalByIdAsync(proposalId);
            var funders = await _proposalWorkflow.GetProposalFundersByProposalWalletIdAsync(proposal.WalletId);

            return proposal.User?.Id == userId || funders.Any(f => f.User.Id == userId);
        }

        private async Task<IEnumerable<JournalEntryModel>> TransferFunds(FundsRequest fundsRequest)
        {
            var amountAsCurrency = fundsRequest.AmountRequested.ToString("C2");
            var proposal = await _proposalWorkflow.GetProposalByIdAsync(fundsRequest.Proposal!.Id);
            var proposalHasFunds = await _proposalWorkflow.GetProposalByIdAsync(fundsRequest.Proposal!.Id);

            var balanceAvailable = await _proposalWorkflow.ProposalHasAmountAvailable(fundsRequest.Proposal!.Id, fundsRequest.AmountRequested);
            if (!balanceAvailable)
            {
                throw new InvalidOperationException(
                    $"{nameof(Proposal)} with ID '{fundsRequest.Proposal.Id}' does not have enough money " +
                    $"to fund {nameof(FundsRequest)} '{fundsRequest.Id}' for {amountAsCurrency}");
            }

            var fundTransferModel = new FundTransferInputModel
            {
                Amount = fundsRequest.AmountRequested,
                UserId = Constants.ServiceMasterUserId,
                FromWalletId = proposal.WalletId,
                ToWalletId = fundsRequest.User!.WalletId,
                ProposalId = fundsRequest.Proposal.Id,
            };

            var (debit, credit) = await _walletWorkflow.CreateJournalEntriesAsync(
                fundTransferModel,
                Constants.JournalEntryReceivedFunding,
                fundTransferModel.Amount.ToString("C2"),
                proposal.Title
            );

            await _notificationWorkflow.CreateNotificationAsync(
                "Your requested funds have been released!",
                $"/proposal/{proposal.Id}/funding",
                fundsRequest.User.Id
            );

            return [new JournalEntryModel(debit), new JournalEntryModel(credit)];
        }
    }
}
