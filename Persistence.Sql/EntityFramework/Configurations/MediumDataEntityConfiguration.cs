using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class MediumDataEntityConfiguration : DataEntityConfigurationBase<MediumDataEntity>, IEntityTypeConfiguration<MediumDataEntity>
    {
        public void Configure(EntityTypeBuilder<MediumDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(media => media.User);

            builder
                .HasOne(media => media.FundsRequestReview);
            
            builder
                .Property(media => media.FileName)
                .IsRequired();

            builder
                .Property(media => media.FileData)
                .IsRequired();

            builder
                .Property(media => media.MimeType)
                .IsRequired();
        }
    }
}
