using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class FundsRequestReviewRequirementModel
    {
        public FundsRequestReviewRequirementModel(FundsRequestReviewRequirement requirement)
        {
            Id = requirement.Id;
            CreatedAt = requirement.CreatedAt;
            Description = requirement.Description;
            IsMet = requirement.IsMet;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string Description { get; set; }

        public bool IsMet { get; set; }
    }
}
