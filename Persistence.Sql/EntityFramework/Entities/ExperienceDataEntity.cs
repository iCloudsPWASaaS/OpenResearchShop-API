using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("experiences", Schema = "public")]
    public class ExperienceDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity User { get; set; }

        public Guid OrganisationId { get; set; }
        
        [ForeignKey(nameof(OrganisationId))]
        public OrganisationDataEntity? Organisation { get; set; }

        public required string Position { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string? Responsibilities { get; set; }

        public string? Accomplishments { get; set; }

        public static Expression<Func<ExperienceDataEntity, Experience>> Projection
        {
            get
            {
               return x => new Experience(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Organisation != null
                        ? OrganisationDataEntity.Projection.Compile().Invoke(x.Organisation)
                        : null,
                    x.Position,
                    x.StartDate,
                    x.EndDate,
                    x.Responsibilities,
                    x.Accomplishments);
            }
        }

        public Experience ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
