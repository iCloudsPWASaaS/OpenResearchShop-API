using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class NotificationDataEntityConfiguration : DataEntityConfigurationBase<NotificationDataEntity>, IEntityTypeConfiguration<NotificationDataEntity>
    {
        public void Configure(EntityTypeBuilder<NotificationDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(media => media.User);

            builder
                .Property(media => media.NotificationText)
                .IsRequired();

            builder
                .Property(media => media.Href)
                .IsRequired(false);

            builder
                .Property(media => media.NotificationClickedAt)
                .IsRequired(false);
        }
    }
}
