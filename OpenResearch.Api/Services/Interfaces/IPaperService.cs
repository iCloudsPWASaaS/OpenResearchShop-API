using Common;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface IPaperService
    {
        public Task<PaperModel> CreatePaperAsync(IFormFile file, PaperInputModel paperModel, UserModel user);

        public Task<PaperModel> GetPaperByIdAsync(Guid paperId);

        public Task<PagedItems<PaperModel>> GetPapersPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
        );
    }
}
