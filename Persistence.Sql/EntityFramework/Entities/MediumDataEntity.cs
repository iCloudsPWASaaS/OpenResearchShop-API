using Common.DataTransferObjects;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("media", Schema = "public")]
    public class MediumDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity? User { get; set; }
        public Guid? FundsRequestReviewId { get; set; }

        [ForeignKey(nameof(FundsRequestReviewId))]
        public FundsRequestReviewDataEntity? FundsRequestReview { get; set; }

        public required string FileName { get; set; }

        public required string FileData { get; set; }
        
        public required string MimeType { get; set; }

        public static Expression<Func<MediumDataEntity, Medium>> Projection
        {
            get
            {
                return x => new Medium(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.FundsRequestReviewId,
                    x.FileName,
                    x.FileData,
                    x.MimeType,
                    x.User != null
                        ? UserDataEntity.Projection.Compile().Invoke(x.User)
                        : null);
            }
        }

        public Medium ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
