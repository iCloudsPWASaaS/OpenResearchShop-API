using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("sources", Schema = "public")]
    public class SourceDataEntity : DataEntityBase
    {
        public required string Name { get; set; }

        public string? Type { get; set; }

        public string? Publisher { get; set; }

        public string? PlaceOfPublication { get; set; }

        public ICollection<PublicationDataEntity>? Publications { get; set; }

        public static Expression<Func<SourceDataEntity, Source>> Projection
        {
            get
            {
                return x => new Source(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Name,
                    x.Type,
                    x.Publisher,
                    x.PlaceOfPublication);
            }
        }

        public Source ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
