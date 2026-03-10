using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class PaperRepository : IPaperRepository
    {
        private readonly ITransactionManager _transactionManager;

        public PaperRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<Paper> CreatePaperAsync(
            string title,
            string @abstract,
            Guid userId,
            Guid mediumId,
            Guid projectId
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var paperDataEntity = new PaperDataEntity
            {
                Title = title,
                Abstract = @abstract,
                UserId = userId,
                MediumId = mediumId,
                ProjectId = projectId
            };

            await openResearchContext.Papers.AddAsync(paperDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(paperDataEntity.Id);
        }

        public async Task<Paper> GetPaperByIdAsync(Guid paperId)
        {
            return await GetById(paperId);
        }

        public async Task<IEnumerable<Paper>> GetPapersAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Papers
                .Where(x => includeDeleted || !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = $"%{searchText.ToLower()}%";

                query = query
                    .Where(x => EF.Functions.Like(x.Title.ToLower(), searchText) ||
                                EF.Functions.Like(x.Abstract.ToLower(), searchText));
            }

            if (projectId.HasValue)
            {
                query = query
                    .Where(x => x.ProjectId == projectId);
            }

            if (userId.HasValue)
            {
                query = query
                    .Where(x => x.UserId == userId);
            }

            var papers = await query
                .Select(PaperDataEntity.Projection)
                .ToListAsync();

            return papers;
        }

        public async Task<Paper> UpdatePaperAsync(Paper paper, Guid? mediumId = null)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var paperDataEntity = await openResearchContext
                .Papers
                .FindAsync(paper.Id);

            if (paperDataEntity == null)
            {
                throw new DbUpdateException($"Paper with ID '{paper.Id}' does not exist");
            }

            paperDataEntity.Title = paper.Title;
            paperDataEntity.Abstract = paper.Abstract;
            paperDataEntity.MediumId = mediumId;

            await openResearchContext.SaveChangesAsync();

            return await GetById(paper.Id);
        }

        private async Task<Paper> GetById(Guid paperId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var paper = await openResearchContext.Papers
                .Where(x => !x.IsDeleted)
                .Include(x => x.User)
                .Include(x => x.Organisation)
                .Include(x => x.Project)
                .SingleOrDefaultAsync(x => x.Id == paperId);

            if (paper == null)
            {
                throw new NotFoundException($"{nameof(Paper)} with ID '{paperId}' not found");
            }

            return paper.ToCommonType();
        }
    }
}
