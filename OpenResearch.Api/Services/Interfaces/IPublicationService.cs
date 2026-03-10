using Common;
using OpenResearch.Api.Models;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface IPublicationService
    {
        public Task<PagedItems<PublicationModel>> GetPublicationsAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? userId = null
        );
    }
}
