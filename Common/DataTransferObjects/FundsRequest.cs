using Common.Enums;

namespace Common.DataTransferObjects
{
    public class FundsRequest : ObjectBase
    {
        public FundsRequest(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            decimal amountRequested,
            string reason,
            FundsRequestReview? review,
            FundsRequestStatusEnum status,
            User? user,
            Proposal? proposal)
            : base(id, createdAt, isDeleted)
        {
            AmountRequested = amountRequested;
            Reason = reason;
            Review = review;
            Status = status;
            User = user;
            Proposal = proposal;
        }

        public decimal AmountRequested { get; }

        public string Reason { get; }

        public FundsRequestReview? Review { get; }

        public FundsRequestStatusEnum Status { get; }

        public User? User { get; }

        public Proposal? Proposal { get; }
    }
}
