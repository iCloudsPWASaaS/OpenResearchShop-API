using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class UserTopicDataEntityConfiguration : IEntityTypeConfiguration<UserTopicDataEntity>
    {
        public void Configure(EntityTypeBuilder<UserTopicDataEntity> builder)
        {
            builder
                .HasKey(userTopic => new { userTopic.UserId, userTopic.TopicId });

            builder
                .HasOne(userTopic => userTopic.User)
                .WithMany(user => user.UserTopics)
                .HasForeignKey(userTopic => userTopic.UserId);

            builder
                .HasOne(userTopic => userTopic.Topic)
                .WithMany(topic => topic.UserTopics)
                .HasForeignKey(topic => topic.TopicId);

            builder
                .ToTable("user_topics");
        }
    }
}
