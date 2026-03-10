using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class WalletModel
    {
        public WalletModel(Wallet wallet)
        {
            Id = wallet.Id;
            CreatedAt = wallet.CreatedAt;
            JournalEntries = wallet.JournalEntries.Select(je => new JournalEntryModel(je));
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public IEnumerable<JournalEntryModel> JournalEntries { get; }

        public decimal Balance
        {
            get
            {
                var debit = JournalEntries.Sum(je => je.DebitAmount);
                var credit = JournalEntries.Sum(je => je.CreditAmount);

                return credit - debit;
            }
        }
    }
}
