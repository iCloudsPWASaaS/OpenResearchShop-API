using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("user_topics", Schema = "public")]
    [PrimaryKey(nameof(UserId), nameof(TopicId))]
    public class UserTopicDataEntity
    {
        public Guid UserId { get; set; }
        
        [ForeignKey(nameof(UserId))]
        public UserDataEntity? User { get; set; }
        
        public Guid TopicId { get; set; }
        
        [ForeignKey(nameof(TopicId))]
        public TopicDataEntity? Topic { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public bool IsDeleted { get; set; }
    }
}
