using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class UserOrganisationDataEntityConfiguration : IEntityTypeConfiguration<UserOrganisationDataEntity>
    {
        public void Configure(EntityTypeBuilder<UserOrganisationDataEntity> builder)
        {
            builder
                .HasKey(userOrganisation => new { userOrganisation.UserId, userOrganisation.OrganisationId });

            builder
                .HasOne(userOrganisation => userOrganisation.User)
                .WithMany(user => user.UserOrganisations)
                .HasForeignKey(userOrganisation => userOrganisation.UserId);

            builder
                .HasOne(userOrganisation => userOrganisation.Organisation)
                .WithMany(organisation => organisation.UserOrganisations)
                .HasForeignKey(userOrganisation => userOrganisation.OrganisationId);

            builder
                .ToTable("user_organisations");
        }
    }
}
