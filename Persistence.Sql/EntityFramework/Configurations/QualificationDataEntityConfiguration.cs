using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class QualificationDataEntityConfiguration : DataEntityConfigurationBase<QualificationDataEntity>, IEntityTypeConfiguration<QualificationDataEntity>
    {
        public void Configure(EntityTypeBuilder<QualificationDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(qualification => qualification.User)
                .WithMany(user => user.Qualifications)
                .IsRequired(false);

            builder
                .HasOne(qualification => qualification.Organisation)
                .WithMany()
                .IsRequired(false);

            builder
                .Property(qualification => qualification.Title)
                .IsRequired();

            builder
                .Property(qualification => qualification.YearObtained)
                .IsRequired();
        }
    }
}
