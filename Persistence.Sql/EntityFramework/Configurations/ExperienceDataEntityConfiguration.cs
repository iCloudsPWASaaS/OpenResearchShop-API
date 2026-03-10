using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class ExperienceDataEntityConfiguration : DataEntityConfigurationBase<ExperienceDataEntity>, IEntityTypeConfiguration<ExperienceDataEntity>
    {
        public void Configure(EntityTypeBuilder<ExperienceDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(experience => experience.User)
                .WithMany(user => user.Experiences)
                .IsRequired(false);

            builder
                .HasOne(experience => experience.Organisation);

            builder
                .Property(experience => experience.Position)
                .IsRequired();

            builder
                .Property(experience => experience.StartDate)
                .IsRequired();

            builder
                .Property(experience => experience.EndDate)
                .IsRequired(false);

            builder
                .Property(experience => experience.Responsibilities)
                .IsRequired(false);

            builder
                .Property(experience => experience.Accomplishments)
                .IsRequired(false);
        }
    }
}
 