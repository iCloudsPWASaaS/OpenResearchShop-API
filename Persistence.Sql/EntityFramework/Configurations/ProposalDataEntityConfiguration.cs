using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class ProposalDataEntityConfiguration : DataEntityConfigurationBase<ProposalDataEntity>, IEntityTypeConfiguration<ProposalDataEntity>
    {
        public void Configure(EntityTypeBuilder<ProposalDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(proposal => proposal.User);

            builder
                .HasOne(project => project.Wallet);

            builder
                .HasOne(proposal => proposal.Organisation);

            builder
                .HasOne(proposal => proposal.Project);

            builder
                .Property(proposal => proposal.Title)
                .IsRequired();

            builder
                .Property(proposal => proposal.Summary)
                .IsRequired();

            builder
                .Property(proposal => proposal.Introduction)
                .IsRequired(false);

            builder
                .Property(proposal => proposal.LiteratureReview)
                .IsRequired(false);

            builder
                .Property(proposal => proposal.AimsAndObjectives)
                .IsRequired(false);

            builder
                .Property(proposal => proposal.DesignAndMethodology)
                .IsRequired(false);

            builder
                .Property(proposal => proposal.EthicalConsiderations)
                .IsRequired(false);

            builder
                .Property(proposal => proposal.Budget)
                .IsRequired(false);

            builder
                .Property(proposal => proposal.IsPublished)
                .IsRequired();
        }
    }
}
