using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("tokens", Schema = "public")]
    public class TokenDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity? User { get; set; }

        public Guid? ParentTokenId { get; set; }

        [ForeignKey(nameof(ParentTokenId))]
        public TokenDataEntity? ParentToken { get; set; }

        public Guid TokenTypeId { get; set; }

        [ForeignKey(nameof(TokenTypeId))]
        public TokenTypeDataEntity TokenType { get; set; }

        public Guid? PaperId { get; set; }

        [ForeignKey(nameof(PaperId))]
        public PaperDataEntity? Paper { get; set; }

        public Guid? ProjectId { get; set; }

        [ForeignKey(nameof(ProjectId))]
        public ProjectDataEntity? Project { get; set; }

        public Guid? SuggestionId { get; set; }

        [ForeignKey(nameof(SuggestionId))]
        public SuggestionDataEntity? Suggestion { get; set; }

        public static Expression<Func<TokenDataEntity, Token>> Projection
        {
            get
            {
                return x => new Token(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.User != null
                        ? UserDataEntity.Projection.Compile().Invoke(x.User)
                        : null,
                    x.ParentToken != null
                        ? Projection.Compile().Invoke(x.ParentToken)
                        : null,
                    TokenTypeDataEntity.Projection.Compile().Invoke(x.TokenType),
                    x.Paper != null
                        ? PaperDataEntity.Projection.Compile().Invoke(x.Paper)
                        : null,
                    x.Project != null
                        ? ProjectDataEntity.Projection.Compile().Invoke(x.Project)
                        : null,
                    x.Suggestion != null
                        ? SuggestionDataEntity.Projection.Compile().Invoke(x.Suggestion)
                        : null);
            }
        }

        public Token ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
