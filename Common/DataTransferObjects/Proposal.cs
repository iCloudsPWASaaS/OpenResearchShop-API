namespace Common.DataTransferObjects
{
    public class Proposal : ObjectBase
    {
        public Proposal(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string title,
            string summary,
            string? introduction,
            string? literatureReview,
            string? aimsAndObjectives,
            string? researchDesignAndMethods,
            string? ethicalConsiderations,
            int? budget,
            bool isPublished,
            Guid walletId,
            User? user,
            Organisation? organisation,
            Project? project,
            Wallet? wallet
        )
            : base(id, createdAt, isDeleted)
        {
            Title = title;
            Summary = summary;
            Introduction = introduction;
            LiteratureReview = literatureReview;
            AimsAndObjectives = aimsAndObjectives;
            ResearchDesignAndMethods = researchDesignAndMethods;
            EthicalConsiderations = ethicalConsiderations;
            Budget = budget;
            IsPublished = isPublished;
            WalletId = walletId;
            User = user;
            Organisation = organisation;
            Project = project;
            Wallet = wallet;
        }

        public string Title { get; }

        public string Summary { get; }

        public string? Introduction { get; }

        public string? LiteratureReview { get; }

        public string? AimsAndObjectives { get; }

        public string? ResearchDesignAndMethods { get; }

        public string? EthicalConsiderations { get; }

        public int? Budget { get; }

        public bool IsPublished { get; }

        public Guid WalletId { get; }

        public User? User { get; }

        public Organisation? Organisation { get; }

        public Project? Project { get; }

        public Wallet? Wallet { get; }
    }
}
