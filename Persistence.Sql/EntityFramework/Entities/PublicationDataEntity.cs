using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("publications", Schema = "public")]
    public class PublicationDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity User { get; set; }
        
        public Guid SourceId { get; set; }

        [ForeignKey(nameof(SourceId))]
        public SourceDataEntity? Source { get; set; }

        public string Title { get; set; }

        public string Authors { get; set; }

        public DateTime PublicationDate { get; set; }

        public string? JournalVolume { get; set; }

        public string? JournalIssue { get; set; }

        public string? Pages { get; set; }

        public static Expression<Func<PublicationDataEntity, Publication>> Projection
        {
            get
            {
                return x => new Publication(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Title,
                    x.Authors,
                    x.PublicationDate,
                    x.JournalVolume,
                    x.JournalIssue,
                    x.Pages,
                    x.Source != null
                        ? SourceDataEntity.Projection.Compile().Invoke(x.Source)
                        : null,
                    UserDataEntity.Projection.Compile().Invoke(x.User));
            }
        }

        public Publication ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
