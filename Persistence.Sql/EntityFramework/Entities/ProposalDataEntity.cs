using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("proposals", Schema = "public")]
    public class ProposalDataEntity : DataEntityBase
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserDataEntity? User { get; set; }

        public Guid WalletId { get; set; }

        [ForeignKey(nameof(WalletId))]
        public WalletDataEntity? Wallet { get; set; }

        public Guid? OrganisationId { get; set; }

        [ForeignKey(nameof(OrganisationId))]
        public OrganisationDataEntity? Organisation { get; set; }

        public Guid ProjectId { get; set; }

        [ForeignKey(nameof(ProjectId))]
        public ProjectDataEntity? Project { get; set; }

        public string Title { get; set; }

        public string Summary { get; set; }

        public string? Introduction { get; set; }

        public string? LiteratureReview { get; set; }

        public string? AimsAndObjectives { get; set; }

        public string? DesignAndMethodology { get; set; }

        public string? EthicalConsiderations { get; set; }

        public int? Budget { get; set; }

        public bool IsPublished { get; set; }

        public static Expression<Func<ProposalDataEntity, Proposal>> Projection
        {
            get
            {
                return x => new Proposal(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.Title,
                    x.Summary,
                    x.Introduction,
                    x.LiteratureReview,
                    x.AimsAndObjectives,
                    x.DesignAndMethodology,
                    x.EthicalConsiderations,
                    x.Budget,
                    x.IsPublished,
                    x.WalletId,
                    x.User != null
                        ? UserDataEntity.Projection.Compile().Invoke(x.User)
                        : null,
                    x.Organisation != null
                        ? OrganisationDataEntity.Projection.Compile().Invoke(x.Organisation)
                        : null,
                    x.Project != null
                        ? ProjectDataEntity.Projection.Compile().Invoke(x.Project)
                        : null,
                    x.Wallet != null
                        ? WalletDataEntity.Projection.Compile().Invoke(x.Wallet)
                        : null
                );
            }
        }

        public Proposal ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
