using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("suggestions", Schema = "public")]
    public class SuggestionDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity User { get; set; }

        public Guid? OrganisationId { get; set; }
        
        [ForeignKey(nameof(OrganisationId))]
        public OrganisationDataEntity? Organisation { get; set; }

        public string Title { get; set; }

        public string Summary { get; set; }

        public ICollection<TopicDataEntity> Topics { get; set; }

        public ICollection<SuggestionTopicDataEntity> SuggestionTopics { get; set; }

        public static Expression<Func<SuggestionDataEntity, Suggestion>> Projection
        {
            get
            {
                return x => new Suggestion(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Title,
                    x.Summary,
                    UserDataEntity.Projection.Compile().Invoke(x.User),
                    x.Organisation != null
                        ? OrganisationDataEntity.Projection.Compile().Invoke(x.Organisation)
                        : null,
                    x.Topics != null
                        ? x.Topics.Select(topic => TopicDataEntity.Projection.Compile().Invoke(topic))
                        : null);
            }
        }
        public Suggestion ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
