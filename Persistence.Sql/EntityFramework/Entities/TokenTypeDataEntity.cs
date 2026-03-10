using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("token_types", Schema = "public")]
    public class TokenTypeDataEntity : DataEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public static Expression<Func<TokenTypeDataEntity, TokenType>> Projection
        {
            get
            {
                return x => new TokenType(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Name,
                    x.Description
                );
            }
        }

        public TokenType ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
