using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class FundsRequestReviewModel
    {
        public FundsRequestReviewModel(FundsRequestReview review)
        {
            Id = review.Id;
            CreatedAt = review.CreatedAt;
            ReleaseWithoutRequirements = review.ReleaseWithoutRequirements;
            IsComplete = review.IsComplete;
            Media = review.Media?.Select(m => new MediumModel(m));
            Requirements = review.Requirements?.Select(r => new FundsRequestReviewRequirementModel(r));
            User = review.CreatedByUser != null ? new UserModel(review.CreatedByUser) : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public bool ReleaseWithoutRequirements { get; set; }

        public bool IsComplete { get; set; }

        public IEnumerable<MediumModel>? Media { get; }

        public IEnumerable<FundsRequestReviewRequirementModel>? Requirements { get; set; }

        public UserModel? User { get; set; }
    }
}
