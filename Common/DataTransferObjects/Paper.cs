namespace Common.DataTransferObjects
{
    public class Paper : ObjectBase
    {
        public Paper(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string title,
            string @abstract,
            User? user,
            Medium? medium,
            Organisation? organisation,
            Project? project
        )
            : base(id, createdAt, isDeleted)
        {
            Title = title;
            Abstract = @abstract;
            User = user;
            Medium = medium;
            Organisation = organisation;
            Project = project;
        }

        public string Title { get; }

        public string Abstract { get; }

        public User? User { get; }

        public Medium? Medium { get; }

        public Organisation? Organisation { get; }

        public Project? Project { get; }
    }
}
