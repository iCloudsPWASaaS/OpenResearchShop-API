using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("papers", Schema = "public")]
    public class PaperDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity? User { get; set; }

        public Guid? MediumId { get; set; }

        [ForeignKey(nameof(MediumId))]
        public MediumDataEntity? Medium { get; set; }

        public Guid? OrganisationId { get; set; }

        [ForeignKey(nameof(OrganisationId))]
        public OrganisationDataEntity? Organisation { get; set; }

        public Guid ProjectId { get; set; }

        [ForeignKey(nameof(ProjectId))]
        public ProjectDataEntity? Project { get; set; }

        public required string Title { get; set; }
        
        public required string Abstract { get; set; }

        public static Expression<Func<PaperDataEntity, Paper>> Projection
        {
            get
            {
                return x => new Paper(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Title,
                    x.Abstract,
                    x.User != null
                        ? UserDataEntity.Projection.Compile().Invoke(x.User)
                        : null,
                    x.Medium != null
                        ? MediumDataEntity.Projection.Compile().Invoke(x.Medium)
                        : null,
                    x.Organisation != null
                        ? OrganisationDataEntity.Projection.Compile().Invoke(x.Organisation)
                        : null,
                    x.Project != null
                        ? ProjectDataEntity.Projection.Compile().Invoke(x.Project)
                        : null);
            }
        }

        public Paper ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
