using Common;
using Common.DataTransferObjects;
using Common.Exceptions;
using OpenResearch.Api.Models.Inputs;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class ProjectWorkflow : WorkflowBase<Project>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IWalletRepository _walletRepository;

        public ProjectWorkflow(
            IProjectRepository projectRepository,
            IWalletRepository walletRepository
        )
        {
            _projectRepository = projectRepository ?? throw new ArgumentNullException(nameof(projectRepository));
            _walletRepository = walletRepository ?? throw new ArgumentNullException(nameof(walletRepository));
        }

        public async Task<Project> UpsertProjectAsync(ProjectInputModel projectModel, Guid? userId = null)
        {
            Wallet? wallet = null;
            if (!projectModel.ProjectId.HasValue)
            {
                wallet = await _walletRepository.CreateWalletAsync();
            }

            var newProject = await _projectRepository.UpsertProjectAsync(
                projectModel.ProjectId,
                projectModel.IsOpenAccess,
                projectModel.Title,
                projectModel.Summary,
                projectModel.SuggestionId,
                wallet?.Id,
                userId
            );

            await _projectRepository.CreateProjectTopicLinks(newProject.Id, projectModel.TopicIds);

            return newProject;
        }

        public async Task<Project> GetProjectByIdAsync(Guid projectId)
        {
            var project = await _projectRepository.GetProjectByIdAsync(projectId);
            if (project == null)
            {
                throw new NotFoundException($"{nameof(Project)} with ID '{projectId}' not found");
            }

            return project;
        }

        public async Task<PagedItems<Project>> GetProjectsPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? userId = null
        )
        {
            var projects = await _projectRepository.GetProjectsAsync(false, searchText, userId);
            return GetPagedItems(projects, pageNumber, pageSize);
        }
    }
}
