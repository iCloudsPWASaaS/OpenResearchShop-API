using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IOrganisationRepository
    {
        public Task<Organisation> CreateOrganisationAsync(bool isPartnered, string name, string? description, string? website, Guid? organisationTypeId);

        public Task<Organisation> GetOrganisationByIdAsync(Guid organisationId);
        
        public Task<IEnumerable<Organisation>> GetOrganisationsByUserIdAsync(Guid userId);

        public Task<IEnumerable<Organisation>> GetAllOrganisationsAsync();
        
        public Task CreateUserOrganisationLinks(Guid userId, IEnumerable<Guid> organisationIds);
    }
}
