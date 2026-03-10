using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;

namespace OpenResearch.Api.Services
{
    public class OrganisationService : IOrganisationService
    {
        private readonly OrganisationWorkflow _organisationWorkflow;

        public OrganisationService(OrganisationWorkflow organisationWorkflow)
        {
            _organisationWorkflow = organisationWorkflow ?? throw new ArgumentNullException(nameof(organisationWorkflow));
        }

        public async Task<OrganisationModel> CreateOrganisation(OrganisationInputModel organisationInputModel)
        {
            var organisation = await _organisationWorkflow.CreateOrganisationAsync(organisationInputModel);

            return new OrganisationModel(organisation);
        }

        public async Task<OrganisationModel> GetOrganisationByIdAsync(Guid organisationId)
        {
            var organisation = await _organisationWorkflow.GetOrganisationByIdAsync(organisationId);

            return new OrganisationModel(organisation);
        }

        public async Task<IEnumerable<OrganisationModel>> GetOrganisationsByUserIdAsync(Guid userId)
        {
            var organisations = await _organisationWorkflow.GetOrganisationsByUserIdAsync(userId);

            return organisations.Select(o => new OrganisationModel(o));
        }

        public async Task<IEnumerable<OrganisationModel>> GetAllOrganisationsAsync()
        {
            var organisations = await _organisationWorkflow.GetAllOrganisationsAsync();

            return organisations.Select(o => new OrganisationModel(o));
        }
    }
}
