using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class PublicationModel
    {
        public PublicationModel(Publication publication)
        {
            Id = publication.Id;
            CreatedAt = publication.CreatedAt;
            Title = publication.Title;
            Authors = publication.Authors;
            PublicationDate = publication.PublicationDate;
            JournalVolume = publication.JournalVolume;
            JournalIssue = publication.JournalIssue;
            Pages = publication.Pages;
            
            Source = publication.Source != null
                ? new SourceModel(publication.Source)
                : null;
            User = new UserModel(publication.User);
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string Title { get; set; }

        public string Authors { get; set; }

        public DateTime PublicationDate { get; set; }

        public string? JournalVolume { get; set; }

        public string? JournalIssue { get; set; }

        public string? Pages { get; set; }

        public SourceModel? Source { get; set; }

        public UserModel User { get; set; }
    }
}
