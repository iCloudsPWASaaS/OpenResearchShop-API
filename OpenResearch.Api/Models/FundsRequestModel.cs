using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class FundsRequestModel
    {
        public FundsRequestModel(FundsRequest fundsRequest)
        {
            Id = fundsRequest.Id;
            CreatedAt = fundsRequest.CreatedAt;
            AmountRequested = fundsRequest.AmountRequested;
            Reason = fundsRequest.Reason;
            Review = fundsRequest.Review != null
                ? new FundsRequestReviewModel(fundsRequest.Review)
                : null;
            Status = (int)fundsRequest.Status;

            Proposal = fundsRequest.Proposal != null
                ? new ProposalModel(fundsRequest.Proposal, [])
                : null;
            User = fundsRequest.User != null
               ? new UserModel(fundsRequest.User)
               : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public decimal AmountRequested { get; }

        public string Reason { get; }

        public int Status { get; set; }

        public FundsRequestReviewModel? Review { get; set; }

        public ProposalModel? Proposal { get; }

        public UserModel? User { get; }
    }
}
