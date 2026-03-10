using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("funds_request_reviews", Schema = "public")]
    public class FundsRequestReviewDataEntity : DataEntityBase
    {
        public Guid FundsRequestId { get; set; }

        [ForeignKey(nameof(FundsRequestId))]
        public FundsRequestDataEntity? Request { get; set; }

        public Guid? CreatedByUserId { get; set; }

        [ForeignKey(nameof(CreatedByUserId))]
        public UserDataEntity? CreatedByUser { get; set; }

        public bool ReleaseWithoutRequirements { get; set; }

        public Guid? CompletedByUserId { get; set; }

        [ForeignKey(nameof(CompletedByUserId))]
        public UserDataEntity? CompletedByUser { get; set; }

        public bool IsComplete { get; set; }

        public ICollection<MediumDataEntity>? Media { get; set; }

        public ICollection<FundsRequestReviewRequirementDataEntity>? Requirements { get; set; }

        public static Expression<Func<FundsRequestReviewDataEntity, FundsRequestReview>> Projection
        {
            get
            {
                return x => new FundsRequestReview(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.ReleaseWithoutRequirements,
                    x.CreatedByUser != null
                        ? UserDataEntity.Projection.Compile().Invoke(x.CreatedByUser)
                        : null,
                    x.IsComplete,
                    x.CompletedByUser != null
                        ? UserDataEntity.Projection.Compile().Invoke(x.CompletedByUser)
                        : null,
                    x.Media != null && x.Media.Any()
                        ? x.Media.Select(MediumDataEntity.Projection.Compile().Invoke)
                        : null,
                    x.Requirements != null && x.Requirements.Any()
                        ? x.Requirements.Select(FundsRequestReviewRequirementDataEntity.Projection.Compile().Invoke)
                        : null
                );
            }
        }

        public FundsRequestReview ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
