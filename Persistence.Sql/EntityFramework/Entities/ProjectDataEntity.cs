using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("projects", Schema = "public")]
    public class ProjectDataEntity : DataEntityBase
    {
        public Guid? SuggestionId { get; set; }
        [ForeignKey(nameof(SuggestionId))]
        public SuggestionDataEntity? Suggestion { get; set; }

        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity? User { get; set; }

        public Guid? OrganisationId { get; set; }
        [ForeignKey(nameof(OrganisationId))]
        public OrganisationDataEntity? Organisation { get; set; }

        public Guid WalletId { get; set; }

        [ForeignKey(nameof(WalletId))]
        public WalletDataEntity? Wallet { get; set; }

        public bool IsOpenAccess { get; set; }

        public string Title { get; set; }

        public string? Summary { get; set; }
        
        public ICollection<TopicDataEntity> Topics { get; set; }
        
        public ICollection<ProjectTopicDataEntity> ProjectTopics { get; set; }

        public static Expression<Func<ProjectDataEntity, Project>> Projection
        {
            get
            {
                return x => new Project(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.IsOpenAccess,
                    x.Title,
                    x.Summary,
                    x.Suggestion != null
                        ? SuggestionDataEntity.Projection.Compile().Invoke(x.Suggestion)
                        : null,
                    x.User != null
                        ? UserDataEntity.Projection.Compile().Invoke(x.User)
                        : null,
                    x.Organisation != null
                        ? OrganisationDataEntity.Projection.Compile().Invoke(x.Organisation)
                        : null,
                    x.Topics != null
                        ? x.Topics.Select(topic => TopicDataEntity.Projection.Compile().Invoke(topic))
                        : null,
                    x.Wallet != null
                        ? WalletDataEntity.Projection.Compile().Invoke(x.Wallet)
                        : null
                );
            }
        }

        public Project ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
