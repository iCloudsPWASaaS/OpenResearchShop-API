using Common.DataTransferObjects;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface IFundsRequestService
    {
        public Task<FundsRequestModel> CreateFundsRequestAsync(FundsRequestInputModel fundsRequestModel, Guid userId);

        public Task<IEnumerable<FundsRequestModel>> GetFundsRequestsAsync(
            Guid? proposalId = null,
            Guid? userId = null
        );

        public Task ReviewFundsRequestAsync(UserModel userModel, FundsRequestReviewInputModel reviewFundsRequestModel);

        public Task<FundsRequestModel> UpdateFundsRequestAsync(Guid fundsRequestId, FundsRequestInputModel fundsRequestModel);

        public Task<bool> UserCanInteractWithFundingRequests(Guid userId, Guid proposalId);
    }
}