using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using System.Net.WebSockets;
using Common.DataTransferObjects;
using Common.Enums;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("funds_requests", Schema = "public")]
    public class FundsRequestDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity? User { get; set; }

        public Guid ProposalId { get; set; }

        [ForeignKey(nameof(ProposalId))]
        public ProposalDataEntity? Proposal { get; set; }

        public decimal AmountRequested { get; set; }

        public required string Reason { get; set; }

        public required FundsRequestStatusEnum Status { get; set; }

        public FundsRequestReviewDataEntity? Review { get; set; }

        public static Expression<Func<FundsRequestDataEntity, FundsRequest>> Projection
        {
            get
            {
                return x => new FundsRequest(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.AmountRequested,
                    x.Reason,
                    x.Review != null
                        ? FundsRequestReviewDataEntity.Projection.Compile().Invoke(x.Review)
                        : null,
                    x.Status,
                    x.User != null
                        ? UserDataEntity.Projection.Compile().Invoke(x.User)
                        : null,
                    x.Proposal != null
                        ? ProposalDataEntity.Projection.Compile().Invoke(x.Proposal)
                        : null);
            }
        }

        public FundsRequest ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
