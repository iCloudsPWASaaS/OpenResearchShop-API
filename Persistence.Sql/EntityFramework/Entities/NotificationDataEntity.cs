using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("notifications", Schema = "public")]
    public class NotificationDataEntity: DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity? User { get; set; }
        
        public required string NotificationText { get; set; }

        public string? Href { get; set; }

        public DateTime? NotificationClickedAt { get; set; }
        
        public static Expression<Func<NotificationDataEntity, Notification>> Projection
        {
            get
            {
                return x => new Notification(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.NotificationText,
                    x.Href,
                    x.NotificationClickedAt,
                    x.User != null
                    ? UserDataEntity.Projection.Compile().Invoke(x.User)
                    : null);
            }
        }

        public Notification ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }

    }

}
