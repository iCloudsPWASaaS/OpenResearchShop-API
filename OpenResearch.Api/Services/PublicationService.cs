using Common;
using OpenResearch.Api.Models;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;
using Common.DataTransferObjects;

namespace OpenResearch.Api.Services
{
    public class PublicationService : IPublicationService
    {
        private readonly PublicationWorkflow _publicationWorkflow;

        public PublicationService(PublicationWorkflow publicationWorkflow)
        {
            _publicationWorkflow = publicationWorkflow ?? throw new ArgumentNullException(nameof(publicationWorkflow));
        }

        public async Task<PagedItems<PublicationModel>> GetPublicationsAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? userId = null)
        {
            var publications = await _publicationWorkflow.GetPublicationsAsync(pageNumber, pageSize, searchText, userId: userId);
            return GetPagedModelItems(publications);
        }

        private PagedItems<PublicationModel> GetPagedModelItems(PagedItems<Publication> pagedItems)
        {
            return new PagedItems<PublicationModel>(
                pagedItems.Items.Select(x => new PublicationModel(x)),
                pagedItems.PageNumber,
                pagedItems.PageSize,
                pagedItems.TotalItems);
        }
    }
}
