using Common.DataTransferObjects;
using OpenResearch.Api.Models.Inputs;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class OrganisationWorkflow
    {
        private readonly IOrganisationRepository _organisationRepository;

        public OrganisationWorkflow(IOrganisationRepository organisationRepository)
        {
            _organisationRepository = organisationRepository ?? throw new ArgumentNullException(nameof(organisationRepository));
        }

        public async Task<Organisation> CreateOrganisationAsync(OrganisationInputModel organisationInputModel)
        {
            return await _organisationRepository.CreateOrganisationAsync(
                organisationInputModel.IsPartnered,
                organisationInputModel.Name,
                organisationInputModel.Description,
                organisationInputModel.Website,
                organisationInputModel.OrganisationTypeId);
        }

        public Task<Organisation> GetOrganisationByIdAsync(Guid organisationId)
        {
            return _organisationRepository.GetOrganisationByIdAsync(organisationId);
        }

        public Task<IEnumerable<Organisation>> GetOrganisationsByUserIdAsync(Guid userId)
        {
            return _organisationRepository.GetOrganisationsByUserIdAsync(userId);
        }

        public Task<IEnumerable<Organisation>> GetAllOrganisationsAsync()
        {
            return _organisationRepository.GetAllOrganisationsAsync();
        }
    }
}
