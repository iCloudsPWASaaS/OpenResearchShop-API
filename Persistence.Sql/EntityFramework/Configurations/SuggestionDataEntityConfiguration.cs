using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Configurations
{
    internal class SuggestionDataEntityConfiguration : DataEntityConfigurationBase<SuggestionDataEntity>, IEntityTypeConfiguration<SuggestionDataEntity>
    {
        public void Configure(EntityTypeBuilder<SuggestionDataEntity> builder)
        {
            ConfigureBase(builder);

            builder
                .HasOne(suggestion => suggestion.User);

            builder
                .HasOne(suggestion => suggestion.Organisation);

            builder
               .HasMany(suggestion => suggestion.Topics)
               .WithMany(topic => topic.Suggestions)
               .UsingEntity<SuggestionTopicDataEntity>(
                   j => j
                       .HasOne(suggestionTopic => suggestionTopic.Topic)
                       .WithMany(topic => topic.SuggestionTopics)
                       .HasForeignKey(suggestionTopic => suggestionTopic.TopicId),
                   j => j
                       .HasOne(suggestionTopic => suggestionTopic.Suggestion)
                       .WithMany(suggestion => suggestion.SuggestionTopics)
                       .HasForeignKey(suggestionTopic => suggestionTopic.SuggestionId));

            builder
                .Property(suggestion => suggestion.Title)
                .IsRequired();

            builder
                .Property(suggestion => suggestion.Summary)
                .IsRequired();
        }
    }
}
