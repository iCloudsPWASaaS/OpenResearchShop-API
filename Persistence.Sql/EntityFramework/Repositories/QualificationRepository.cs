using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class QualificationRepository: IQualificationRepository
    {
        private readonly ITransactionManager _transactionManager;

        public QualificationRepository(ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<Qualification> CreateQualificationAsync(
            Guid userId, 
            Guid organisationId, 
            string title, 
            string yearObtained)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var qualificationDataExperience = new QualificationDataEntity
            {
                UserId = userId,
                OrganisationId = organisationId,
                Title = title,
                YearObtained = yearObtained
            };

            await openResearchContext.Qualifications.AddAsync(qualificationDataExperience);
            await openResearchContext.SaveChangesAsync();

            return await GetQualificationAsyncByUserAndOrganisationAndTitle(userId, organisationId, title);
        }

        public async Task<Qualification> GetQualificationAsyncByUserAndOrganisationAndTitle(
            Guid userId,
            Guid? organisationId,
            string title)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var qualification = await openResearchContext.Qualifications
                .Where(x => x.UserId == userId && x.OrganisationId == organisationId && x.Title == title)
                .Select(QualificationDataEntity.Projection)
                .FirstOrDefaultAsync();

            if (qualification == null)
            {
                throw new NotFoundException($"Qualification not found");
            }

            return qualification;
        }
    }
}
