using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class PublicationRepository : IPublicationRepository
    {
        private readonly ITransactionManager _transactionManager;

        public PublicationRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<IEnumerable<Publication>> GetPublicationsAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? userId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Publications
                .Where(x => includeDeleted || !x.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = $"%{searchText.ToLower()}%";

                query = query
                    .Where(x => EF.Functions.Like(x.Title.ToLower(), searchText));
            }

            if (userId.HasValue)
            {
                query = query
                    .Where(x => x.UserId == userId);
            }

            var publications = await query
                .Select(PublicationDataEntity.Projection)
                .ToListAsync();

            return publications;
        }

        private async Task<Publication> GetById(Guid publicationId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var publication = await openResearchContext.Publications
                .Where(x => !x.IsDeleted)
                .SingleOrDefaultAsync(x => x.Id == publicationId);

            if (publication == null)
            {
                throw new NotFoundException($"{nameof(Publication)} with ID '{publicationId}' not found");
            }

            return publication.ToCommonType();
        }
    }
}
