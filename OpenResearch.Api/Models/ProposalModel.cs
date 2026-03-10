using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class ProposalModel
    {
        public ProposalModel(Proposal proposal, IEnumerable<Funder> funders)
        {
            Id = proposal.Id;
            CreatedAt = proposal.CreatedAt;
            Title = proposal.Title;
            Summary = proposal.Summary;
            Introduction = proposal.Introduction;
            LiteratureReview = proposal.LiteratureReview;
            AimsAndObjectives = proposal.AimsAndObjectives;
            ResearchDesignAndMethods = proposal.ResearchDesignAndMethods;
            EthicalConsiderations = proposal.EthicalConsiderations;
            Budget = proposal.Budget;
            IsPublished = proposal.IsPublished;
            WalletId = proposal.WalletId;

            Funders = funders.Select(funder => new FunderModel(funder));

            User = proposal.User != null
                ? new UserModel(proposal.User)
                : null;
            Organisation = proposal.Organisation != null
                ? new OrganisationModel(proposal.Organisation)
                : null;
            Project = proposal.Project != null
                ? new ProjectModel(proposal.Project)
                : null;
            Wallet = proposal.Wallet != null
                ? new WalletModel(proposal.Wallet)
                : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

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

        public bool IsFullyFunded => Budget - (Funders?.Sum(f => f.Amount) ?? 0) <= 0;

        public UserModel? User { get; }

        public OrganisationModel? Organisation { get; }

        public ProjectModel? Project { get; }
        
        public WalletModel? Wallet { get; }

        public IEnumerable<FunderModel>? Funders { get; set; }
    }
}
