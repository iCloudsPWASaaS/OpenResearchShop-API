using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    [Table("journal_entries", Schema = "public")]
    public class JournalEntryDataEntity : DataEntityBase
    {
        public required Guid UserId { get; set; }

        public required Guid WalletId { get; set; }

        [ForeignKey(nameof(WalletId))]
        public WalletDataEntity? Wallet { get; set; }

        public required string ActionType { get; set; }

        public required string Description { get; set; }

        public required decimal DebitAmount { get; set; }

        public required decimal CreditAmount { get; set; }

        public required Guid TransactionKey { get; set; }

        public static Expression<Func<JournalEntryDataEntity, JournalEntry>> Projection
        {
            get
            {
                return x => new JournalEntry(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.UserId,
                    x.WalletId,
                    x.ActionType,
                    x.Description,
                    x.DebitAmount,
                    x.CreditAmount,
                    x.TransactionKey
                );
            }
        }

        public JournalEntry ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
