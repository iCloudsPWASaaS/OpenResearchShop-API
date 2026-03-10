using Common.DataTransferObjects;
using Common.Enums;
using Common.Exceptions;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class FundsRequestWorkflow : WorkflowBase<FundsRequest>
    {
        private readonly IFundsRequestRepository _fundsRequestRepository;
        private readonly IFundsRequestReviewRepository _fundsRequestReviewRepository;
        private readonly IFundsRequestReviewRequirementRepository _fundsRequestReviewRequirementRepository;
        private readonly IMediumRepository _mediaRepository;
        private readonly IJournalEntryRepository _journalEntryRepository;

        public FundsRequestWorkflow(
            IFundsRequestRepository fundsRequestRepository,
            IFundsRequestReviewRepository fundsRequestReviewRepository,
            IFundsRequestReviewRequirementRepository fundsRequestReviewRequirementRepository,
            IJournalEntryRepository journalEntryRepository,
            IMediumRepository mediaRepository
        )
        {
            _fundsRequestRepository = fundsRequestRepository ?? throw new ArgumentNullException(nameof(fundsRequestRepository));
            _fundsRequestReviewRepository = fundsRequestReviewRepository ?? throw new ArgumentNullException(nameof(fundsRequestReviewRepository));
            _fundsRequestReviewRequirementRepository = fundsRequestReviewRequirementRepository ?? throw new ArgumentNullException(nameof(fundsRequestReviewRequirementRepository));
            _journalEntryRepository = journalEntryRepository ?? throw new ArgumentNullException(nameof(journalEntryRepository));
            _mediaRepository = mediaRepository ?? throw new ArgumentNullException(nameof(mediaRepository));
        }

        public Task<FundsRequest> CreateFundsRequestAsync(FundsRequestInputModel requestModel, Guid userId)
        {
            return _fundsRequestRepository.CreateFundsRequestAsync(
                requestModel.AmountRequested,
                requestModel.Reason,
                requestModel.ProposalId!,
                userId);
        }

        public async Task<FundsRequest> GetFundsRequestByIdAsync(Guid fundsRequestId)
        {
            var fundsRequest = await _fundsRequestRepository.GetFundsRequestByIdAsync(fundsRequestId);
            if (fundsRequest == null)
            {
                throw new NotFoundException($"{nameof(FundsRequest)} with ID '{fundsRequestId}' not found.");
            }

            return fundsRequest;
        }

        public Task<IEnumerable<FundsRequest>> GetFundsRequestsAsync(
            Guid? proposalId = null,
            Guid? userId = null
        )
        {
            return _fundsRequestRepository.GetFundsRequestsAsync(false, proposalId, userId);
        }

        public Task<FundsRequest> UpdateFundsRequestAsync(
            Guid fundsRequestId,
            FundsRequestInputModel fundsRequestModel
        )
        {
            return _fundsRequestRepository.UpdateFundsRequestAsync(
                fundsRequestId,
                fundsRequestModel.AmountRequested,
                fundsRequestModel.Reason
            );
        }

        public async Task CompleteFundsRequestAsync(
            FundsRequest fundsRequest, 
            Guid releaserUserId,
            bool releaseWithoutRequirements,
            Guid? fundsRequestReviewId = null
        )
        {
            await _fundsRequestReviewRepository.UpsertCompleteFundsRequestReviewAsync(
                fundsRequest.Id,
                releaserUserId,
                releaseWithoutRequirements,
                fundsRequestReviewId
            );

            await _fundsRequestRepository.SetFundsRequestComplete(fundsRequest.Id);
        }

        public async Task UpsertMediaAsync(Guid fundsRequestId, Guid? fundsRequestReviewId, Guid reviewerUserId, IEnumerable<MediumInputModel> media)
        {
            foreach (var medium in media)
            {
                if (medium?.FileData == null || medium?.FileData.Length == 0)
                {
                    continue;
                }

                var fileExists = await _mediaRepository.FileExists(medium!.FileData.GetHashCode(), fundsRequestId);
                if (fileExists)
                {
                    break;
                }

                await _mediaRepository.CreateMediumAsync(
                    medium.FileName,
                    medium.FileData,
                    medium.MimeType,
                    reviewerUserId,
                    fundsRequestReviewId
                );
            }
        }

        public async Task UpsertRequirementsAsync(Guid fundsRequestId, Guid? fundsRequestReviewId, Guid reviewerUserId, IEnumerable<FundsRequestReviewRequirementInputModel> requirements)
        {
            FundsRequestReview? fundsRequestReview = null;
            if (fundsRequestReviewId.HasValue)
            {
                fundsRequestReview = await _fundsRequestReviewRepository.GetFundsRequestReviewByIdAsync(fundsRequestReviewId.Value);
            }

            var newRequirements = requirements.Where(r => !r.Id.HasValue || r.Id == Guid.Empty);
            if (newRequirements.Any() && fundsRequestReview is null)
            {
                fundsRequestReview = await _fundsRequestReviewRepository.CreateFundsRequestReviewAsync(
                    fundsRequestId,
                    reviewerUserId,
                    false);
            }

            foreach (var requirement in newRequirements)
            {
                await _fundsRequestReviewRequirementRepository.CreateFundsRequestReviewRequirementAsync(
                    fundsRequestReview!.Id,
                    requirement.Description,
                    requirement.IsMet
                );
            }

            var existingRequirements = requirements.Where(r => r.Id.HasValue && r.Id != Guid.Empty);
            foreach (var requirement in existingRequirements)
            {
                await _fundsRequestReviewRequirementRepository.UpdateFundsRequestReviewRequirementAsync(
                    requirement.Id!.Value,
                    requirement.Description,
                    requirement.IsMet,
                    reviewerUserId
                );
            }
        }
    }
}
