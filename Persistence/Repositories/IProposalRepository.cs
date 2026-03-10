using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IProposalRepository
    {
        public Task<Proposal> UpsertProposalAsync(
            Guid? proposalId,
            string title,
            string summary,
            string? introduction,
            string? literatureReview,
            string? aimsAndObjectives,
            string? researchDesignAndMethods,
            string? ethicalConsiderations,
            int? budget,
            Guid projectId,
            Guid? userId,
            Guid? walletId
        );

        public Task<Proposal> GetProposalByIdAsync(Guid proposalId, bool includeWallet = false);

        public Task<Proposal> GetProposalByProjectIdAsync(Guid projectId);

        public Task<IEnumerable<Proposal>> GetProposalsAsync(
            bool includeDeleted = false,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
        );
    }
}
