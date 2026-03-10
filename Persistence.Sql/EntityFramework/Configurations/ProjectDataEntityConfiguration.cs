using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class ProjectDataEntityConfiguration : DataEntityConfigurationBase<ProjectDataEntity>, IEntityTypeConfiguration<ProjectDataEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(project => project.Suggestion);

            builder
                .HasOne(project => project.User);

            builder
                .HasOne(project => project.Wallet);

            builder
                .HasOne(project => project.Organisation);

            builder
              .HasMany(project => project.Topics)
              .WithMany(topic => topic.Projects)
              .UsingEntity<ProjectTopicDataEntity>(
                  j => j
                      .HasOne(projectTopic => projectTopic.Topic)
                      .WithMany(topic => topic.ProjectTopics)
                      .HasForeignKey(projectTopic => projectTopic.TopicId),
                  j => j
                      .HasOne(projectTopic => projectTopic.Project)
                      .WithMany(project => project.ProjectTopics)
                      .HasForeignKey(projectTopic => projectTopic.ProjectId));

            builder
                .Property(project => project.IsOpenAccess)
                .IsRequired();

            builder
                .Property(project => project.Title)
                .IsRequired();

            builder
                .Property(project => project.Summary)
                .IsRequired(false);
        }
    }
}
