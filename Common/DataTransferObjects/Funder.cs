namespace Common.DataTransferObjects
{
    public class Funder
    {
        public Funder(User user, IEnumerable<JournalEntry> journalEntries)
        {
            User = user;
            JournalEntries = journalEntries;
        }

        public User User { get; set; }

        public IEnumerable<JournalEntry> JournalEntries { get; set; }
    }
}
