using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class FundsRequestDataEntityConfiguration : DataEntityConfigurationBase<FundsRequestDataEntity>, IEntityTypeConfiguration<FundsRequestDataEntity>
    {
        public void Configure(EntityTypeBuilder<FundsRequestDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(request => request.User);

            builder
                .HasOne(request => request.Review)
                .WithOne(review => review.Request)
                .IsRequired(false);

            builder
                .Property(request => request.AmountRequested)
                .IsRequired();

            builder
                .Property(request => request.Reason)
                .IsRequired();

            builder
                .Property(request => request.Status)
                .IsRequired();
        }
    }
}
