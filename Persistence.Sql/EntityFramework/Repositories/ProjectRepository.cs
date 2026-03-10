using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ITransactionManager _transactionManager;

        public ProjectRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<Project> UpsertProjectAsync(
            Guid? projectId,
            bool isOpenAccess,
            string title,
            string summary,
            Guid? suggestionId,
            Guid? walletId,
            Guid? userId
        )
        {
            if (!projectId.HasValue)
            {
                if (!userId.HasValue || !walletId.HasValue)
                {
                    throw new InvalidOperationException("User ID and wallet ID are required to create a new project");
                }

                return await CreateProjectAsync(isOpenAccess, title, summary, suggestionId, walletId.Value, userId.Value);
            }

            return await UpdateProjectAsync(projectId.Value, isOpenAccess, title, summary);
        }

        public async Task<Project> GetProjectByIdAsync(Guid projectId)
        {
            return await GetById(projectId);
        }

        public async Task<IEnumerable<Project>> GetProjectsAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? userId = null
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Projects
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = $"%{searchText.ToLower()}%";

                query = query
                    .Where(x => EF.Functions.Like(x.Title.ToLower(), searchText) ||
                                (x.Summary != null && EF.Functions.Like(x.Summary.ToLower(), searchText)));
            }

            if (userId.HasValue)
            {
                query = query
                    .Where(x => x.UserId == userId.Value);
            }

            var projectIds = await query
                .Select(x => x.Id)
                .ToListAsync();

            var projects = await GetNonCyclicProjectsByIdsAsync(projectIds, includeDeleted);

            return projects.Select(x => x.ToCommonType());
        }

        private async Task<Project> CreateProjectAsync(
            bool isOpenAccess,
            string title,
            string summary,
            Guid? suggestionId,
            Guid walletId,
            Guid userId
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var projectDataEntity = new ProjectDataEntity
            {
                IsOpenAccess = isOpenAccess,
                Title = title,
                Summary = summary,
                SuggestionId = suggestionId,
                UserId = userId,
                WalletId = walletId
            };

            await openResearchContext.Projects.AddAsync(projectDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(projectDataEntity.Id);
        }

        private async Task<Project> UpdateProjectAsync(
            Guid projectId,
            bool isOpenAccess,
            string title,
            string summary
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var projectDataEntity = await openResearchContext.Projects
                .FindAsync(projectId);

            if (projectDataEntity == null)
            {
                throw new InvalidOperationException($"Project with ID '{projectId}' does not exist");
            }

            openResearchContext.Projects.Update(projectDataEntity);

            projectDataEntity.IsOpenAccess = isOpenAccess;
            projectDataEntity.Title = title;
            projectDataEntity.Summary = summary;

            await openResearchContext.SaveChangesAsync();

            return await GetById(projectId);
        }

        private async Task<Project> GetById(Guid projectId)
        {
            var projects = await GetNonCyclicProjectsByIdsAsync([projectId]);
            var project = projects.FirstOrDefault();
            if (project == null)
            {
                throw new NotFoundException($"{nameof(Project)} with ID '{projectId}' does not exist");
            }

            return project.ToCommonType();
        }

        public async Task CreateProjectTopicLinks(Guid projectId, IEnumerable<Guid> topicIds)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var existingTopics = await openResearchContext.ProjectTopics
                .Where(pt => pt.ProjectId == projectId)
                .ToListAsync();

            var newIds = topicIds.Except(existingTopics.Select(pt => pt.TopicId));
            var newRecords = newIds.Select(topicId => new ProjectTopicDataEntity
            {
                TopicId = topicId,
                ProjectId = projectId
            });

            await openResearchContext.ProjectTopics.AddRangeAsync(newRecords);

            var deletedIds = existingTopics.Where(pt => pt.IsDeleted).Select(pt => pt.TopicId);
            var idsToRenew = topicIds.Intersect(deletedIds);

            var recordsToRenew = await openResearchContext.ProjectTopics
                .Where(pt => pt.ProjectId == projectId && idsToRenew.Contains(pt.TopicId))
                .ToListAsync();

            openResearchContext.ProjectTopics.UpdateRange(recordsToRenew);
            foreach (var record in recordsToRenew)
            {
                record.IsDeleted = false;
            }

            var activeIds = existingTopics.Where(pt => !pt.IsDeleted).Select(pt => pt.TopicId);
            var idsToRemove = activeIds.Except(topicIds);

            var recordsToRemove = await openResearchContext.ProjectTopics
                .Where(pt => pt.ProjectId == projectId && idsToRemove.Contains(pt.TopicId))
                .ToListAsync();

            openResearchContext.ProjectTopics.UpdateRange(recordsToRemove);
            foreach (var record in recordsToRemove)
            {
                record.IsDeleted = true;
            }

            await openResearchContext.SaveChangesAsync();
        }

        private async Task<IQueryable<ProjectDataEntity>> GetNonCyclicProjectsByIdsAsync(IReadOnlyCollection<Guid> projectIds, bool includeDeleted = false)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Projects
                .Where(x => includeDeleted || !x.IsDeleted)
                .Where(x => projectIds.Contains(x.Id))
                .Include(x => x.User)
                .Include(x => x.Organisation)
                .Include(x => x.ProjectTopics)
                    .ThenInclude(st => st.Topic)
                    .ThenInclude(t => t.Discipline);

            var projects = await query.ToListAsync();

            foreach (var project in projects)
            {
                project.Topics = project.ProjectTopics
                    .Where(st => !st.IsDeleted)
                    .Select(st => st.Topic!)
                    .ToList();
            }

            return projects.AsQueryable();
        }
    }
}
