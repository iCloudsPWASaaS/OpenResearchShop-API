using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IProjectRepository
    {
        public Task<Project> UpsertProjectAsync(
            Guid? projectId,
            bool isOpenAccess,
            string title,
            string summary,
            Guid? suggestionId,
            Guid? walletId,
            Guid? userId
        );

        public Task<Project> GetProjectByIdAsync(Guid proposalId);

        public Task<IEnumerable<Project>> GetProjectsAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? userId = null
        );

        public Task CreateProjectTopicLinks(
            Guid projectId,
            IEnumerable<Guid> topicIds
        );
    }
}
