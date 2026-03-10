using System.Linq.Expressions;
using Common.DataTransferObjects;

namespace Persistence.Sql.EntityFramework.Entities
{
    public class WalletDataEntity : DataEntityBase
    {
        public ICollection<JournalEntryDataEntity>? JournalEntries { get; set; }

        public static Expression<Func<WalletDataEntity, Wallet>> Projection
        {
            get
            {
                return x => new Wallet(
                    x.Id,
                    x.CreatedAt,
                    x.IsDeleted,
                    x.JournalEntries != null
                        ? x.JournalEntries.Select(j => JournalEntryDataEntity.Projection.Compile().Invoke(j)).ToList()
                        : new List<JournalEntry>()
                );
            }
        }

        public Wallet ToCommonType()
        {
            return Projection.Compile().Invoke(this);
        }
    }
}
