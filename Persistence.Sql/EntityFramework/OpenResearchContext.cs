using Microsoft.EntityFrameworkCore;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework
{
    public class OpenResearchContext : DbContext
    {
        public OpenResearchContext(DbContextOptions options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OpenResearchContext).Assembly);
        }

        public virtual DbSet<ContactDetailsDataEntity> ContactDetails { get; init; }

        public virtual DbSet<ExperienceDataEntity> Experiences { get; init; }

        public virtual DbSet<JournalEntryDataEntity> JournalEntries { get; init; }

        public virtual DbSet<MediumDataEntity> Media { get; init; }
        
        public virtual DbSet<NotificationDataEntity> Notifications { get; init; }

        public virtual DbSet<OrganisationDataEntity> Organisations { get; init; }

        public virtual DbSet<PaperDataEntity> Papers { get; init; }

        public virtual DbSet<ProjectDataEntity> Projects { get; init; }

        public virtual DbSet<ProjectTopicDataEntity> ProjectTopics { get; init; }
        
        public virtual DbSet<ProposalDataEntity> Proposals { get; init; }

        public virtual DbSet<PublicationDataEntity> Publications { get; init; }

        public virtual DbSet<QualificationDataEntity> Qualifications { get; init; }

        public virtual DbSet<FundsRequestDataEntity> FundsRequests { get; init; }

        public virtual DbSet<FundsRequestReviewDataEntity> FundsRequestReviews { get; init; }

        public virtual DbSet<FundsRequestReviewRequirementDataEntity> FundsRequestReviewRequirements { get; init; }

        public virtual DbSet<SourceDataEntity> Sources { get; init; }

        public virtual DbSet<SuggestionDataEntity> Suggestions { get; init; }
        
        public virtual DbSet<SuggestionTopicDataEntity> SuggestionTopics { get; init; }

        public virtual DbSet<TokenDataEntity> Tokens { get; init; }

        public virtual DbSet<TokenTypeDataEntity> TokenTypes { get; init; }

        public virtual DbSet<TopicDataEntity> Topics { get; init; }

        public virtual DbSet<UserDataEntity> Users { get; init; }

        public virtual DbSet<UserOrganisationDataEntity> UserOrganisations { get; init; }

        public virtual DbSet<UserTopicDataEntity> UserTopics { get; init; }

        public virtual DbSet<WalletDataEntity> Wallets { get; init; }
    }
}
