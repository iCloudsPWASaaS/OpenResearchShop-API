using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class FundsRequestReviewRepository : IFundsRequestReviewRepository
    {
        private readonly ITransactionManager _transactionManager;

        public FundsRequestReviewRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<FundsRequestReview> CreateFundsRequestReviewAsync(
            Guid fundsRequestId,
            Guid userId,
            bool releaseWithoutRequirements
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var fundsRequestReviewDataEntity = new FundsRequestReviewDataEntity
            {
                FundsRequestId = fundsRequestId,
                CreatedByUserId = userId,
                ReleaseWithoutRequirements = releaseWithoutRequirements
            };

            await openResearchContext.FundsRequestReviews.AddAsync(fundsRequestReviewDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(fundsRequestReviewDataEntity.Id);
        }

        public Task<FundsRequestReview> GetFundsRequestReviewByIdAsync(Guid fundsRequestReviewId)
        {
            return GetById(fundsRequestReviewId);
        }

        public async Task<FundsRequestReview> UpsertCompleteFundsRequestReviewAsync(
            Guid fundsRequestId,
            Guid userId,
            bool releaseWithoutRequirements,
            Guid? fundsRequestReviewId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            FundsRequestReviewDataEntity? fundsRequestReviewDataEntity = null;

            if (fundsRequestReviewId.HasValue)
            {
                fundsRequestReviewDataEntity = await openResearchContext.FundsRequestReviews
                    .FindAsync(fundsRequestReviewId);
            }

            if (fundsRequestReviewDataEntity is not null)
            {
                fundsRequestReviewDataEntity.ReleaseWithoutRequirements = releaseWithoutRequirements;
                fundsRequestReviewDataEntity.IsComplete = true;
                fundsRequestReviewDataEntity.CompletedByUserId = userId;
            }
            else
            {
                fundsRequestReviewDataEntity = new FundsRequestReviewDataEntity
                {
                    FundsRequestId = fundsRequestId,
                    CreatedByUserId = userId,
                    ReleaseWithoutRequirements = releaseWithoutRequirements,
                    IsComplete = true,
                    CompletedByUserId = userId
                };

                await openResearchContext.FundsRequestReviews.AddAsync(fundsRequestReviewDataEntity);
            }

            await openResearchContext.SaveChangesAsync();

            return await GetById(fundsRequestReviewDataEntity.Id);
        }

        private async Task<FundsRequestReview> GetById(Guid fundsRequestReviewId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var fundsRequestReviewDataEntity = await openResearchContext.FundsRequestReviews
                .Include(x => x.CreatedByUser)
                .Include(x => x.CompletedByUser)
                .Include(x => x.Requirements)
                .FirstOrDefaultAsync(x => x.Id == fundsRequestReviewId);

            if (fundsRequestReviewDataEntity == null)
            {
                throw new NotFoundException($"{nameof(FundsRequestReview)} with ID '{fundsRequestReviewId}' does not exist");
            }

            return fundsRequestReviewDataEntity.ToCommonType();
        }
    }
}
