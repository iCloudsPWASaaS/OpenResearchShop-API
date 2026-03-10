using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class PublicationDataEntityConfiguration : DataEntityConfigurationBase<PublicationDataEntity>, IEntityTypeConfiguration<PublicationDataEntity>
    {
        public void Configure(EntityTypeBuilder<PublicationDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(publication => publication.User);

            builder
                .HasOne(publication => publication.Source);

            builder
                .Property(publication => publication.Title)
                .IsRequired();

            builder
                .Property(publication => publication.Authors)
                .IsRequired();

            builder
                .Property(publication => publication.PublicationDate)
                .IsRequired();

            builder
                .HasOne(publication => publication.Source);

            builder
                .Property(publication => publication.JournalVolume)
                .IsRequired(false);

            builder
                .Property(publication => publication.JournalIssue)
                .IsRequired(false);

            builder
                .Property(publication => publication.Pages)
                .IsRequired(false);
        }
    }
}
