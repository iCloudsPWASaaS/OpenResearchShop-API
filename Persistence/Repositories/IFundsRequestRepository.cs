using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IFundsRequestRepository
    {
        Task<FundsRequest> CreateFundsRequestAsync(decimal amountRequested, string reason, Guid proposalId, Guid userId);
        
        Task<FundsRequest> GetFundsRequestByIdAsync(Guid fundsRequestId);
        
        Task<IEnumerable<FundsRequest>> GetFundsRequestsAsync(
            bool includeDeleted = false,
            Guid? proposalId = null,
            Guid? userId = null
        );

        Task<FundsRequest> UpdateFundsRequestAsync(
            Guid fundsRequestId,
            decimal amountRequested,
            string reason
        );

        Task<FundsRequest> SetFundsRequestComplete(Guid fundsRequestId);
    }
}