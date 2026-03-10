using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface IOrganisationService
    {
        public Task<OrganisationModel> CreateOrganisation(OrganisationInputModel organisationInputModel);
        
        public Task<OrganisationModel> GetOrganisationByIdAsync(Guid organisationId);

        public Task<IEnumerable<OrganisationModel>> GetOrganisationsByUserIdAsync(Guid userId);

        public Task<IEnumerable<OrganisationModel>> GetAllOrganisationsAsync();
    }
}
