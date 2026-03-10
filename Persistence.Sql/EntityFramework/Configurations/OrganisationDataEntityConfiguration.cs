using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class OrganisationDataEntityConfiguration : DataEntityConfigurationBase<OrganisationDataEntity>, IEntityTypeConfiguration<OrganisationDataEntity>
    {
        public void Configure(EntityTypeBuilder<OrganisationDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(organisation => organisation.OrganisationType);

            builder
                .Property(organisation => organisation.IsPartnered)
                .IsRequired();

            builder
                .Property(organisation => organisation.Name)
                .IsRequired();

            builder
                .Property(organisation => organisation.Description)
                .IsRequired(false);

            builder
                .Property(organisation => organisation.Website)
                .IsRequired(false);
        }
    }
}
