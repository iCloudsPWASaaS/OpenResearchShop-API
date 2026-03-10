namespace Common.DataTransferObjects
{
    public class Discipline : ObjectBase
    {
        public string DisciplineName { get; }

        public string? Description { get; }

        public Discipline(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string disciplineName,
            string? description
        )
            : base(id, createdAt, isDeleted)
        {
            DisciplineName = disciplineName;
            Description = description;
        }
    }
}
