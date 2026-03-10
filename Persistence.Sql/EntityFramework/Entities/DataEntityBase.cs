using System.ComponentModel.DataAnnotations;

namespace Persistence.Sql.EntityFramework.Entities
{
    public class DataEntityBase
    {
        [Key]
        public Guid Id { get; init; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;
    }
}
