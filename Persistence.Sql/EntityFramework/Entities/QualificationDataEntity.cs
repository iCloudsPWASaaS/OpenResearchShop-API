using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("qualifications", Schema = "public")]
    public class QualificationDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity User { get; set; }

        public Guid OrganisationId { get; set; }

        [ForeignKey(nameof(OrganisationId))]
        public OrganisationDataEntity? Organisation { get; set; }

        public required string Title { get; set; }

        public required string YearObtained { get; set; }

        public static Expression<Func<QualificationDataEntity, Qualification>> Projection
        {
            get
            {
                return x => new Qualification(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Title,
                    x.Organisation != null
                        ? OrganisationDataEntity.Projection.Compile().Invoke(x.Organisation)
                        : null,
                    x.YearObtained);
            }
        }

        public Qualification ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
