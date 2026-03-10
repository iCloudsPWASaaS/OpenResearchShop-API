using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class FundsRequestReviewDataEntityConfiguration : DataEntityConfigurationBase<FundsRequestReviewDataEntity>, IEntityTypeConfiguration<FundsRequestReviewDataEntity>
    {
        public void Configure(EntityTypeBuilder<FundsRequestReviewDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(review => review.CreatedByUser);

            builder
                .Property(requirement => requirement.ReleaseWithoutRequirements)
                .IsRequired();

            builder
                .HasMany(review => review.Media)
                .WithOne(media => media.FundsRequestReview)
                .IsRequired(false);

            builder
                .HasMany(review => review.Requirements)
                .WithOne(requirement => requirement.Review)
                .IsRequired(false);
        }
    }
}
