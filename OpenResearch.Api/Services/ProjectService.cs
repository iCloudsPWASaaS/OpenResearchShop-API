using Common;
using Common.DataTransferObjects;
using Common.Enums;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;
using Persistence.Sql;

namespace OpenResearch.Api.Services
{
    public class ProjectService : IProjectService
    {
        private readonly ITransactionManager _transactionManager;
        private readonly NotificationWorkflow _notificationWorkflow;
        private readonly ProjectWorkflow _projectWorkflow;
        private readonly ProposalWorkflow _proposalWorkflow;
        private readonly TokenWorkflow _tokenWorkflow;

        public ProjectService(
            ITransactionManager transactionManager,
            NotificationWorkflow notificationWorkflow,
            ProjectWorkflow projectWorkflow,
            ProposalWorkflow proposalWorkflow,
            TokenWorkflow tokenWorkflow
        )
        {
            _transactionManager = transactionManager ?? throw new ArgumentNullException(nameof(transactionManager));
            _notificationWorkflow = notificationWorkflow ?? throw new ArgumentNullException(nameof(notificationWorkflow));
            _projectWorkflow = projectWorkflow ?? throw new ArgumentNullException(nameof(projectWorkflow));
            _proposalWorkflow = proposalWorkflow ?? throw new ArgumentNullException(nameof(proposalWorkflow));
            _tokenWorkflow = tokenWorkflow ?? throw new ArgumentNullException(nameof(tokenWorkflow));
        }

        public async Task<ProjectModel> CreateProjectAsync(ProjectInputModel projectModel, Guid userId)
        {
            try
            {
                await _transactionManager.BeginTransactionAsync();

                var project = await _projectWorkflow.UpsertProjectAsync(projectModel, userId);

                var tokens = new List<TokenInputModel>
                {
                    TokenInputModel.CreateProjectTokenInputModel(Guid.Empty, TokenTypeEnum.MASTER, project.Id),
                    TokenInputModel.CreateProjectTokenInputModel(userId, TokenTypeEnum.CREATOR, project.Id),
                    TokenInputModel.CreateProjectTokenInputModel(userId, TokenTypeEnum.IP, project.Id),
                };

                await _tokenWorkflow.MintTokensAsync(tokens);

                await _notificationWorkflow.CreateTopicNotificationsAsync(
                    EntityTypeEnum.PROJECT,
                    project.Id,
                    project.Title,
                    projectModel.TopicIds,
                    userId);

                await _transactionManager.CommitTransactionAsync();

                return new ProjectModel(project);
            }
            catch
            {
                await _transactionManager.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<ProjectModel> GetProjectByIdAsync(Guid projectId)
        {
            var project = await _projectWorkflow.GetProjectByIdAsync(projectId);

            return new ProjectModel(project);
        }

        public async Task<PagedItems<ProjectModel>> GetProjectsPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? userId = null
        )
        {
            var projects = await _projectWorkflow.GetProjectsPagedAsync(pageNumber, pageSize, searchText, userId);
            return GetPagedModelItems(projects);
        }

        private PagedItems<ProjectModel> GetPagedModelItems(PagedItems<Project> pagedItems)
        {
            return new PagedItems<ProjectModel>(
                pagedItems.Items.Select(x => new ProjectModel(x)),
                pagedItems.PageNumber,
                pagedItems.PageSize,
                pagedItems.TotalItems);
        }
    }
}
