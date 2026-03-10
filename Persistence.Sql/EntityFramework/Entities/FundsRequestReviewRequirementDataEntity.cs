using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("funds_request_review_requirements", Schema = "public")]
    public class FundsRequestReviewRequirementDataEntity : DataEntityBase
    {
        public Guid FundsRequestReviewId { get; set; }

        [ForeignKey(nameof(FundsRequestReviewId))]
        public FundsRequestReviewDataEntity? Review { get; set; }

        public required string Description { get; set; }

        public Guid? MarkedMetByUserId { get; set; }

        [ForeignKey(nameof(MarkedMetByUserId))]
        public UserDataEntity? MarkedMetByUser { get; set; }

        public bool IsMet { get; set; }

        public static Expression<Func<FundsRequestReviewRequirementDataEntity, FundsRequestReviewRequirement>> Projection
        {
            get
            {
                return x => new FundsRequestReviewRequirement(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Description,
                    x.MarkedMetByUser != null
                        ? UserDataEntity.Projection.Compile().Invoke(x.MarkedMetByUser)
                        : null,
                    x.IsMet
                );
            }
        }

        public FundsRequestReviewRequirement ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
