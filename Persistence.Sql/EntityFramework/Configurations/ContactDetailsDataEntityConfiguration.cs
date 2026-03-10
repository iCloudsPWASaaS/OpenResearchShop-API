using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class ContactDetailsDataEntityConfiguration : DataEntityConfigurationBase<ContactDetailsDataEntity>, IEntityTypeConfiguration<ContactDetailsDataEntity>
    {
        public void Configure(EntityTypeBuilder<ContactDetailsDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(contactDetails => contactDetails.User)
                .WithMany(user => user.ContactDetails)
                .IsRequired(false);

            builder
                .Property(contactDetails => contactDetails.ContactType)
                .IsRequired();

            builder
                .Property(contactDetails => contactDetails.ContactDetail)
                .IsRequired();
        }
    }
}
