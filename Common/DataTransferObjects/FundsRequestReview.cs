namespace Common.DataTransferObjects
{
    public class FundsRequestReview : ObjectBase
    {
        public FundsRequestReview(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            bool releaseWithoutRequirements,
            User? createdByUser,
            bool isComplete,
            User? completedByUser,
            IEnumerable<Medium>? media,
            IEnumerable<FundsRequestReviewRequirement>? requirements
        )
            : base(id, createdAt, isDeleted)
        {
            ReleaseWithoutRequirements = releaseWithoutRequirements;
            CreatedByUser = createdByUser;
            IsComplete = isComplete;
            CompletedByUser = completedByUser;
            Media = media;
            Requirements = requirements;
        }

        public bool ReleaseWithoutRequirements { get; set; }

        public User? CreatedByUser { get; set; }

        public bool IsComplete { get; set; }
        
        public User? CompletedByUser { get; set; }

        public IEnumerable<Medium>? Media { get; }

        public IEnumerable<FundsRequestReviewRequirement>? Requirements { get; set; }
    }
}
