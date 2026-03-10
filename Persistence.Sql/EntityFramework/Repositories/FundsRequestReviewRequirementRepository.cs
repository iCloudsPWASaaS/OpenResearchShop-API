using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class FundsRequestReviewRequirementRepository : IFundsRequestReviewRequirementRepository
    {
        private readonly ITransactionManager _transactionManager;

        public FundsRequestReviewRequirementRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<FundsRequestReviewRequirement> CreateFundsRequestReviewRequirementAsync(
            Guid fundsRequestReviewId,
            string description,
            bool isMet
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var fundsRequestReviewRequirementDataEntity = new FundsRequestReviewRequirementDataEntity
            {
                FundsRequestReviewId = fundsRequestReviewId,
                Description = description,
                IsMet = isMet
            };

            await openResearchContext.FundsRequestReviewRequirements.AddAsync(fundsRequestReviewRequirementDataEntity);
            await openResearchContext.SaveChangesAsync();

            return fundsRequestReviewRequirementDataEntity.ToCommonType();
        }

        public async Task<FundsRequestReviewRequirement> UpdateFundsRequestReviewRequirementAsync(
            Guid fundsRequestReviewRequirementId,
            string? description = null,
            bool? isMet = null,
            Guid? reviewerUserId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var fundsRequestReviewRequirementDataEntity = await openResearchContext.FundsRequestReviewRequirements
                .FirstOrDefaultAsync(x => x.Id == fundsRequestReviewRequirementId);

            if (fundsRequestReviewRequirementDataEntity is null)
            {
                throw new NotFoundException($"{nameof(FundsRequestReviewRequirement)} not found");
            }

            openResearchContext.FundsRequestReviewRequirements.Update(fundsRequestReviewRequirementDataEntity);

            fundsRequestReviewRequirementDataEntity.Description = description ?? fundsRequestReviewRequirementDataEntity.Description;
            fundsRequestReviewRequirementDataEntity.IsMet = isMet ?? fundsRequestReviewRequirementDataEntity.IsMet;
            fundsRequestReviewRequirementDataEntity.MarkedMetByUserId = reviewerUserId ?? fundsRequestReviewRequirementDataEntity.MarkedMetByUserId;

            await openResearchContext.SaveChangesAsync();

            return fundsRequestReviewRequirementDataEntity.ToCommonType();
        }

        public async Task<FundsRequestReviewRequirement> SetFundsRequestReviewRequirementIsMetAsync(
            Guid fundsRequestReviewRequirementId,
            Guid reviewerUserId
        )
        {
            return await UpdateFundsRequestReviewRequirementAsync(fundsRequestReviewRequirementId, null, true, reviewerUserId);
        }
    }
}
