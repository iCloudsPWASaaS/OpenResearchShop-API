namespace Common.DataTransferObjects
{
    public class Wallet : ObjectBase
    {
        public Wallet(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            IEnumerable<JournalEntry> journalEntries
        )
            : base(id, createdAt, isDeleted)
        {
            JournalEntries = journalEntries;
        }

        public IEnumerable<JournalEntry> JournalEntries;
    }
}
