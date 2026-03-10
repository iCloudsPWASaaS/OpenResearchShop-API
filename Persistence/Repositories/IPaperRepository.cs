using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IPaperRepository
    {
        public Task<Paper> CreatePaperAsync(
            string title,
            string @abstract,
            Guid userId,
            Guid mediumId,
            Guid projectId
        );

        public Task<Paper> GetPaperByIdAsync(Guid paperId);

        public Task<IEnumerable<Paper>> GetPapersAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
        );

        public Task<Paper> UpdatePaperAsync(Paper paper, Guid? mediumId = null);
    }
}
