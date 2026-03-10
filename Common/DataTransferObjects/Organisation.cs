namespace Common.DataTransferObjects
{
    public class Organisation : ObjectBase
    {
        public Organisation(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            OrganisationType? organisationType,
            bool isPartnered,
            string name,
            string? description,
            string? website,
            IEnumerable<User>? users)
            : base(id, createdAt, isDeleted)
        {
            OrganisationType = organisationType;
            IsPartnered = isPartnered;
            Name = name;
            Description = description;
            Website = website;
            Users = users;
        }

        public OrganisationType? OrganisationType { get; }

        public bool IsPartnered { get; }

        public string Name { get; }

        public string? Description { get; }

        public string? Website { get; }

        public IEnumerable<User>? Users { get; }
    }
}
