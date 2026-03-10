using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class UserDataEntityConfiguration : DataEntityConfigurationBase<UserDataEntity>, IEntityTypeConfiguration<UserDataEntity>
    {
        public void Configure(EntityTypeBuilder<UserDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(user => user.Wallet);

            builder
                .HasMany(user => user.ContactDetails)
                .WithOne(contactDetails => contactDetails.User)
                .IsRequired(false);

            builder
                .HasMany(user => user.Experiences)
                .WithOne(experience => experience.User)
                .IsRequired(false);

            builder
                .HasMany(user => user.Proposals)
                .WithOne(proposal => proposal.User)
                .IsRequired(false);

            builder
                .HasMany(user => user.Projects)
                .WithOne(project => project.User)
                .IsRequired(false);

            builder
               .HasMany(user => user.Publications)
               .WithOne(publication => publication.User)
               .IsRequired(false);

            builder
                .HasMany(user => user.Qualifications)
                .WithOne(qualification => qualification.User)
                .IsRequired(false);

            builder
                .HasMany(user => user.Suggestions)
                .WithOne(suggestion => suggestion.User)
                .IsRequired(false);

            builder
                .HasMany(user => user.Topics)
                .WithMany(topic => topic.Users)
                .UsingEntity<UserTopicDataEntity>(
                    j => j
                        .HasOne(userTopic => userTopic.Topic)
                        .WithMany(topic => topic.UserTopics)
                        .HasForeignKey(userTopic => userTopic.TopicId),
                    j => j
                        .HasOne(userTopic => userTopic.User)
                        .WithMany(user => user.UserTopics)
                        .HasForeignKey(userTopic => userTopic.UserId));

            builder
                .HasMany(user => user.Organisations)
                .WithMany(organisation => organisation.Users)
                .UsingEntity<UserOrganisationDataEntity>(
                    j => j
                        .HasOne(userOrganisation => userOrganisation.Organisation)
                        .WithMany(organisation => organisation.UserOrganisations)
                        .HasForeignKey(userOrganisation => userOrganisation.OrganisationId),
                    j => j.HasOne(userOrganisation => userOrganisation.User)
                        .WithMany(user => user.UserOrganisations)
                        .HasForeignKey(userOrganisation => userOrganisation.UserId));

            builder
                .Property(user => user.Email)
                .IsRequired(false);

            builder
                .Property(user => user.FamilyName)
                .IsRequired();

            builder
                .Property(user => user.GivenName)
                .IsRequired();

            builder
                .Property(user => user.Locale)
                .IsRequired(false);

            builder
                .Property(user => user.PictureUrl)
                .IsRequired(false);

            builder
                .Property(user => user.PersonalStatement)
                .IsRequired(false);

            builder
                .Property(user => user.ResearchContributions)
                .IsRequired(false);

            builder
                .Property(user => user.SkillsAndExpertise)
                .IsRequired(false);

            builder
                .Property(user => user.Website)
                .IsRequired(false);

            builder
               .Property(user => user.RefreshToken)
               .IsRequired(false);

            builder
                .Property(user => user.RefreshTokenExpiry)
                .IsRequired(false);
        }
    }
}
