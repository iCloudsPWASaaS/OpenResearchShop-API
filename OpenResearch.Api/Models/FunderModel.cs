using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class FunderModel
    {
        public FunderModel(Funder funder)
        {
            User = new UserModel(funder.User);
            JournalEntries = funder.JournalEntries.Select(je => new JournalEntryModel(je));
        }

        public UserModel User { get; }

        public IEnumerable<JournalEntryModel> JournalEntries { get; }

        public decimal Amount => JournalEntries.Sum(je => je.CreditAmount);
    }
}
