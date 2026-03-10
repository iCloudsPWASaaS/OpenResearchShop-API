using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class ExperienceRepository : IExperienceRepository
    {
        private readonly ITransactionManager _transactionManager;

        public ExperienceRepository(ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<Experience> CreateExperienceAsync(
            string position,
            DateTime startDate,
            DateTime? endTime,
            Guid organisationId,
            string? responsibilities,
            string? accomplishments,
            Guid userId)
        { 
            var openResearchContext = await _transactionManager.GetContext();

            var experienceDataEntity = new ExperienceDataEntity
            {
                UserId = userId,
                Position = position,
                StartDate = startDate,
                EndDate = endTime,
                OrganisationId = organisationId,
                Responsibilities = responsibilities,
                Accomplishments = accomplishments,
            };

            await openResearchContext.Experiences.AddAsync(experienceDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetExperienceByUserAndOrganisationAsync(userId, organisationId);
        }

        public async Task<Experience> GetExperienceByUserAndOrganisationAsync(Guid userId, Guid organisationId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var experience = await openResearchContext.Experiences
                .Where(x => x.UserId == userId && x.OrganisationId == organisationId)
                .Select(ExperienceDataEntity.Projection)
                .FirstOrDefaultAsync();

            if(experience == null)
            {
                throw new NotFoundException($"Experience not found");
            }

            return experience;
        }
    }
}
