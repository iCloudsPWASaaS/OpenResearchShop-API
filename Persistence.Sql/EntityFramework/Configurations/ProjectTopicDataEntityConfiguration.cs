using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class ProjectTopicDataEntityConfiguration : IEntityTypeConfiguration<ProjectTopicDataEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectTopicDataEntity> builder)
        {
            builder
                .HasKey(projectTopic => new { projectTopic.ProjectId, projectTopic.TopicId });

            builder
                .HasOne(projectTopic => projectTopic.Project)
                .WithMany(project => project.ProjectTopics)
                .HasForeignKey(projectTopic => projectTopic.ProjectId);

            builder
                .HasOne(projectTopic => projectTopic.Topic)
                .WithMany(topic => topic.ProjectTopics)
                .HasForeignKey(projectTopic => projectTopic.TopicId);

            builder
                .ToTable("project_topics");
        }
    }
}
