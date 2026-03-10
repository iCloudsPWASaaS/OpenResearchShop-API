using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("project_topics", Schema = "public")]
    [PrimaryKey(nameof(TopicId), nameof(ProjectId))]
    public class ProjectTopicDataEntity
    {
        public Guid TopicId { get; set; }

        [ForeignKey(nameof(TopicId))]
        public TopicDataEntity? Topic { get; set; }

        public Guid ProjectId { get; set; }

        [ForeignKey(nameof(ProjectId))]
        public ProjectDataEntity Project { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;
    }
}