using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("user_organisations", Schema = "public")]
    [PrimaryKey(nameof(UserId), nameof(OrganisationId))]
    public class UserOrganisationDataEntity
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity? User { get; set; }

        public Guid OrganisationId { get; set; }

        [ForeignKey(nameof(OrganisationId))]
        public OrganisationDataEntity? Organisation { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;
    }
}
