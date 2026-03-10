using Common;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface IProposalService
    {
        public Task<ProposalModel> CreateProposalAsync(ProposalInputModel proposalModel, Guid userId);

        public Task<ProposalModel> GetProposalByIdAsync(Guid proposalId);
        
        public Task<ProposalModel> GetProposalByProjectIdAsync(Guid projectId);

        public Task<PagedItems<ProposalModel>> GetProposalsPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchText = null,
            Guid? projectId = null,
            Guid? userId = null
        );

        public Task<IEnumerable<JournalEntryModel>> FundProposalAsync(FundTransferInputModel fundTransferModel);

        public Task<ProposalModel> UpdateProposalAsync(ProposalInputModel proposalModel);
    }
}
