namespace Common.DataTransferObjects
{
    public class Publication : ObjectBase
    {
        public Publication(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string title,
            string authors,
            DateTime publicationDate,
            string? journalVolume,
            string? journalIssue,
            string? pages,
            Source? source,
            User user)
            : base(id, createdAt, isDeleted)
        {
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            JournalVolume = journalVolume;
            JournalIssue = journalIssue;
            Pages = pages;
            Source = source;
            User = user;
        }

        public string Title { get; set; }

        public string Authors { get; set; }

        public DateTime PublicationDate { get; set; }

        public string? JournalVolume { get; set; }

        public string? JournalIssue { get; set; }

        public string? Pages { get; set; }

        public Source? Source { get; set; }

        public User User { get; set; }
    }
}
