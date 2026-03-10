namespace Common.DataTransferObjects
{
    public class OrganisationType : ObjectBase
    {
        public OrganisationType(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string name,
            string? description)
            : base(id, createdAt, isDeleted)
        {
            Name = name;
            Description = description;
        }

        public string Name { get; }

        public string? Description { get; }
    }
}
