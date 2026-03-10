using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IPublicationRepository
    {
        public Task<IEnumerable<Publication>> GetPublicationsAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? userId = null
        );
    }
}
