using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class SuggestionTopicDataEntityConfiguration : IEntityTypeConfiguration<SuggestionTopicDataEntity>
    {
        public void Configure(EntityTypeBuilder<SuggestionTopicDataEntity> builder)
        {
            builder
                .HasKey(suggestionTopic => new { suggestionTopic.SuggestionId, suggestionTopic.TopicId });

            builder
                .HasOne(suggestionTopic => suggestionTopic.Suggestion)
                .WithMany(suggestion => suggestion.SuggestionTopics)
                .HasForeignKey(suggestionTopic => suggestionTopic.SuggestionId);

            builder
                .HasOne(suggestionTopic => suggestionTopic.Topic)
                .WithMany(topic => topic.SuggestionTopics)
                .HasForeignKey(suggestionTopic => suggestionTopic.TopicId);

            builder
                .ToTable("suggestion_topics");
        }
    }
}
