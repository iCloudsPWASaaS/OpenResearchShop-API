using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class ExperienceModel
    {
        public ExperienceModel(Experience experience)
        {
            Id = experience.Id;
            CreatedAt = experience.CreatedAt;
            Position = experience.Position;
            StartDate = experience.StartDate;
            EndDate = experience.EndDate;
            Responsibilities = experience.Responsibilities;
            Accomplishments = experience.Accomplishments;

            Organisation = experience.Organisation != null 
                ? new OrganisationModel(experience.Organisation)
                : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string Position { get; }

        public DateTime StartDate { get; }

        public DateTime? EndDate { get; }

        public string? Responsibilities { get; }

        public string? Accomplishments { get; }

        public OrganisationModel? Organisation { get; }
    }
}
