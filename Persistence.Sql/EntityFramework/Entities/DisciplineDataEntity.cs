using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("disciplines", Schema = "public")]
    public class DisciplineDataEntity : DataEntityBase
    {
        public required string DisciplineName { get; set; }
        
        public string? Description { get; set; }
        
        public ICollection<TopicDataEntity> Topics { get; set; }

        public static Expression<Func<DisciplineDataEntity, Discipline>> Projection
        {
            get
            {
                return x => new Discipline(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.DisciplineName,
                    x.Description);
            }
        }

        public Discipline ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
