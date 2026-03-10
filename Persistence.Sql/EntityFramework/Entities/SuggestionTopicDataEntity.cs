using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("suggestion_topics", Schema = "public")]
    [PrimaryKey(nameof(TopicId), nameof(SuggestionId))]
    public class SuggestionTopicDataEntity
    {
        public Guid TopicId { get; set; }

        [ForeignKey(nameof(TopicId))]
        public TopicDataEntity? Topic { get; set; }

        public Guid SuggestionId { get; set; }

        [ForeignKey(nameof(SuggestionId))]
        public SuggestionDataEntity Suggestion { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;
    }
}
