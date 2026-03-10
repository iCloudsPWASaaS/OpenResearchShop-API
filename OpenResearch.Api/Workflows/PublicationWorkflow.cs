using Common;
using Common.DataTransferObjects;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class PublicationWorkflow : WorkflowBase<Publication>
    {
        private readonly IPublicationRepository _publicationRepository;

        public PublicationWorkflow(IPublicationRepository publicationRepository)
        {
            _publicationRepository = publicationRepository ?? throw new ArgumentNullException(nameof(publicationRepository));
        }

        public async Task<PagedItems<Publication>> GetPublicationsAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? userId = null
        )
        {
            var publications = await _publicationRepository.GetPublicationsAsync(false, searchText, userId);
            return GetPagedItems(publications, pageNumber, pageSize);
        }
    }
}
