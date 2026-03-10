using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class OrganisationModel
    {
        public OrganisationModel(Organisation organisation)
        {
            Id = organisation.Id;
            CreatedAt = organisation.CreatedAt;
            IsPartnered = organisation.IsPartnered;
            Name = organisation.Name;
            Description = organisation.Description;
            Website = organisation.Website;
            OrganisationType = organisation.OrganisationType != null
                ? new OrganisationTypeModel(organisation.OrganisationType)
                : null;
            Users = organisation.Users?.Select(x => new UserModel(x));
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public bool IsPartnered { get; }

        public string Name { get; }

        public string? Description { get; }

        public string? Website { get; }

        public OrganisationTypeModel? OrganisationType { get; }

        public IEnumerable<UserModel>? Users { get; }
    }
}
