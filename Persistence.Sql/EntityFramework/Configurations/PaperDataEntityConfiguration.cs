using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class PaperDataEntityConfiguration : DataEntityConfigurationBase<PaperDataEntity>, IEntityTypeConfiguration<PaperDataEntity>
    {
        public void Configure(EntityTypeBuilder<PaperDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(paper => paper.User);

            builder
                .HasOne(paper => paper.Medium);

            builder
                .HasOne(project => project.Organisation);

            builder
               .HasOne(proposal => proposal.Project);

            builder
                .Property(paper => paper.Title)
                .IsRequired();

            builder
                .Property(paper => paper.Abstract)
                .IsRequired();
        }
    }
}
