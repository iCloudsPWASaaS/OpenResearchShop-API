using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class OrganisationTypeDataEntityConfiguration : DataEntityConfigurationBase<OrganisationTypeDataEntity>, IEntityTypeConfiguration<OrganisationTypeDataEntity>
    {
        public void Configure(EntityTypeBuilder<OrganisationTypeDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .Property(organisation => organisation.Name)
                .IsRequired();

            builder
                .Property(organisation => organisation.Description)
                .IsRequired(false);
        }
    }
}
