using Common;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface IProjectService
    {
        public Task<ProjectModel> CreateProjectAsync(ProjectInputModel projectModel, Guid userId);

        public Task<ProjectModel> GetProjectByIdAsync(Guid projectId);

        public Task<PagedItems<ProjectModel>> GetProjectsPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? userId = null
        );
    }
}
