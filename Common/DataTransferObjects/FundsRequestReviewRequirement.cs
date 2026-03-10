namespace Common.DataTransferObjects
{
    public class FundsRequestReviewRequirement : ObjectBase
    {
        public FundsRequestReviewRequirement(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string description,
            User? markedMetByUser,
            bool isMet
        )
            : base(id, createdAt, isDeleted)
        {
            Description = description;
            MarkedMetByUser = markedMetByUser;
            IsMet = isMet;
        }

        public string Description { get; set; }

        User? MarkedMetByUser { get; set; }

        public bool IsMet { get; set; }
    }
}
