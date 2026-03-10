namespace Common.DataTransferObjects
{
    public class Suggestion : ObjectBase
    {
        public Suggestion(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string title,
            string summary,
            User user,
            Organisation? organisation,
            IEnumerable<Topic>? topics)

            : base(id, createdAt, isDeleted)
        {
            Title = title;
            Summary = summary;
            User = user;
            Organisation = organisation;
            Topics = topics;
        }

        public string Title { get; }

        public string Summary { get; }

        public User User { get; }

        public Organisation? Organisation { get; }
        public IEnumerable<Topic>? Topics { get; }
    }
}
