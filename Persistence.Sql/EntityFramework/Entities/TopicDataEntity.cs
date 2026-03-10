using Common.DataTransferObjects;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("topics", Schema = "public")]
    public class TopicDataEntity : DataEntityBase
    {
        public Guid DisciplineId { get; set; }

        [ForeignKey(nameof(DisciplineId))]
        public DisciplineDataEntity Discipline { get; set; }

        public string TopicName { get; set; }
        
        public string? Description { get; set; }

        public ICollection<ProjectTopicDataEntity>? ProjectTopics { get; set; }

        public ICollection<SuggestionTopicDataEntity>? SuggestionTopics { get; set; }

        public ICollection<UserTopicDataEntity>? UserTopics { get; set; }

        public ICollection<ProjectDataEntity>? Projects { get; set; }

        public ICollection<SuggestionDataEntity>? Suggestions { get; set; }

        public ICollection<UserDataEntity>? Users { get; set; }

        public static Expression<Func<TopicDataEntity, Topic>> Projection
        {
            get
            {
                return x => new Topic(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    DisciplineDataEntity.Projection.Compile().Invoke(x.Discipline),
                    x.TopicName,
                    x.Description);
            }
        }

        public Topic ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
