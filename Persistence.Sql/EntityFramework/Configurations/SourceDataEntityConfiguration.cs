using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class SourceDataEntityConfiguration : DataEntityConfigurationBase<SourceDataEntity>, IEntityTypeConfiguration<SourceDataEntity>
    {
        public void Configure(EntityTypeBuilder<SourceDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasMany(source => source.Publications)
                .WithOne(publication => publication.Source)
                .IsRequired(false);

            builder
                .Property(source => source.Name)
                .IsRequired();

            builder
                .Property(source => source.Type)
                .IsRequired();

            builder
                .Property(source => source.Publisher)
                .IsRequired();

            builder
                .Property(source => source.PlaceOfPublication)
                .IsRequired();
        }
    }
}
