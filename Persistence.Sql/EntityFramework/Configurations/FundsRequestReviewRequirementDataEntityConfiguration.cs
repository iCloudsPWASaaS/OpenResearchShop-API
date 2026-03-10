using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class FundsRequestReviewRequirementDataEntityConfiguration : DataEntityConfigurationBase<FundsRequestReviewRequirementDataEntity>, IEntityTypeConfiguration<FundsRequestReviewRequirementDataEntity>
    {
        public void Configure(EntityTypeBuilder<FundsRequestReviewRequirementDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .Property(requirement => requirement.Description)
                .IsRequired();

            builder
                .Property(requirement => requirement.IsMet)
                .IsRequired();
        }
    }
}
