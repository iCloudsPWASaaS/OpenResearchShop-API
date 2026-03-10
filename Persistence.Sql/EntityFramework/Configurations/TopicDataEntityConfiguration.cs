using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class TopicDataEntityConfiguration : DataEntityConfigurationBase<TopicDataEntity>, IEntityTypeConfiguration<TopicDataEntity>
    {
        public void Configure(EntityTypeBuilder<TopicDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(topic => topic.Discipline);

            builder
                .Property(topic => topic.TopicName)
                .IsRequired(true);

            builder
                .Property(topic => topic.Description)
                .IsRequired(false);
        }
    }
}
