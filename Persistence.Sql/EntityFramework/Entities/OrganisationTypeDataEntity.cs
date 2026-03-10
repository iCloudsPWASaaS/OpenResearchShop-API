using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("organisation_types", Schema = "public")]
    public class OrganisationTypeDataEntity : DataEntityBase
    {
        public required string Name { get; set; }

        public string? Description { get; set; }

        public static Expression<Func<OrganisationTypeDataEntity, OrganisationType>> Projection
        {
            get
            {
                return x => new OrganisationType(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Name,
                    x.Description);
            }
        }

        public OrganisationType ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}