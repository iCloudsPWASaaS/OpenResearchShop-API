using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class OrganisationTypeModel
    {
        public OrganisationTypeModel(OrganisationType organisationType)
        {
            Id = organisationType.Id;
            CreatedAt = organisationType.CreatedAt;
            Name = organisationType.Name;
            Description = organisationType.Description;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string Name { get; }

        public string? Description { get; }
    }
}
