using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IFundsRequestReviewRepository
    {
        public Task<FundsRequestReview> CreateFundsRequestReviewAsync(
            Guid fundsRequestId,
            Guid userId,
            bool releaseWithoutRequirements
        );

        public Task<FundsRequestReview> GetFundsRequestReviewByIdAsync(Guid projectId);

        public Task<FundsRequestReview> UpsertCompleteFundsRequestReviewAsync(
            Guid fundsRequestId,
            Guid userId,
            bool releaseWithoutRequirements,
            Guid? fundsRequestReviewId = null
        );
    }
}
