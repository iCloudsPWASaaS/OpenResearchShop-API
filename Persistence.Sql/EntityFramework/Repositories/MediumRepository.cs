using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class MediumRepository : IMediumRepository
    {
        private readonly ITransactionManager _transactionManager;

        public MediumRepository(ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<Medium> CreateMediumAsync(
            string fileName,
            string fileData,
            string mimeType,
            Guid userId,
            Guid? fundsRequestReviewId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var mediumDataEntity = new MediumDataEntity
            {
                FileName = fileName,
                FileData = fileData,
                MimeType = mimeType,
                UserId = userId,
                FundsRequestReviewId = fundsRequestReviewId
            };

            await openResearchContext.Media.AddAsync(mediumDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(mediumDataEntity.Id);
        }

        public async Task<bool> FileExists(
            int hashCode,
            Guid? fundsRequestReviewId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var media = await openResearchContext.Media
                .Where(x => !x.IsDeleted && 
                            (!fundsRequestReviewId.HasValue || x.FundsRequestReviewId == fundsRequestReviewId.Value))
                .ToListAsync();

            return media.Any(x => x.FileData.GetHashCode() == hashCode);
        }

        private async Task<Medium> GetById(Guid mediumId)
        {
            var openResearchContext = await _transactionManager.GetContext();
            
            var medium = await openResearchContext.Media
                .Where(x => !x.IsDeleted && x.Id == mediumId)
                .Include(x => x.User)
                .SingleOrDefaultAsync(x => x.Id == mediumId);

            if (medium == null)
            {
                throw new NotFoundException($"{nameof(Medium)} with ID '{mediumId}' not found");
            }

            return medium.ToCommonType();
        }
    }
}
