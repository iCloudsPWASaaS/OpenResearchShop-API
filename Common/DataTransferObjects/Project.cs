namespace Common.DataTransferObjects
{
    public class Project : ObjectBase
    {
        public Project(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            bool isOpenAccess,
            string title,
            string? summary,
            Suggestion? suggestion,
            User? user,
            Organisation? organisation,
            IEnumerable<Topic>? topics,
            Wallet? wallet
        )
            : base(id, createdAt, isDeleted)
        {
            IsOpenAccess = isOpenAccess;
            Title = title;
            Summary = summary;
            Suggestion = suggestion;
            User = user;
            Organisation = organisation;
            Topics = topics;
            Wallet = wallet;
        }

        public bool IsOpenAccess { get; }

        public string Title { get; }

        public string? Summary { get; }

        public Suggestion? Suggestion { get; }

        public User? User { get; }

        public Organisation? Organisation { get; }

        public IEnumerable<Topic>? Topics { get; }

        public Wallet? Wallet { get; }
    }
}
