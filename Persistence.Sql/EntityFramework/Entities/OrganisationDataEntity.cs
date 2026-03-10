using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("organisations", Schema = "public")]
    public class OrganisationDataEntity : DataEntityBase
    {
        public Guid? OrganisationTypeId { get; set; }

        [ForeignKey(nameof(OrganisationTypeId))]
        public OrganisationTypeDataEntity? OrganisationType { get; set; }

        public bool IsPartnered { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public string? Website { get; set; }

        public ICollection<UserDataEntity>? Users { get; set; }
        
        public ICollection<UserOrganisationDataEntity>? UserOrganisations { get; set; }

        public static Expression<Func<OrganisationDataEntity, Organisation>> Projection
        {
            get
            {
                return x => new Organisation(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.OrganisationType != null
                        ? OrganisationTypeDataEntity.Projection.Compile().Invoke(x.OrganisationType)
                        : null,
                    x.IsPartnered,
                    x.Name,
                    x.Description,
                    x.Website,
                    x.Users != null
                        ? x.Users.Select(UserDataEntity.Projection.Compile().Invoke)
                        : null);
            }
        }

        public Organisation ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}