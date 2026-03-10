using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IFundsRequestReviewRequirementRepository
    {
        public Task<FundsRequestReviewRequirement> CreateFundsRequestReviewRequirementAsync(
            Guid fundsRequestReviewId,
            string description,
            bool isMet
        );

        public Task<FundsRequestReviewRequirement> UpdateFundsRequestReviewRequirementAsync(
            Guid fundsRequestReviewRequirementId,
            string? description = null,
            bool? isMet = null,
            Guid? reviewerUserId = null
        );

        public Task<FundsRequestReviewRequirement> SetFundsRequestReviewRequirementIsMetAsync(
            Guid fundsRequestReviewRequirementId,
            Guid reviewerUserId
        );
    }
}
