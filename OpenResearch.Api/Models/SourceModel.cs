using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class SourceModel
    {
        public SourceModel(Source source)
        {
            Id = source.Id;
            CreatedAt = source.CreatedAt;
            Name = source.Name;
            Type = source.Type;
            Publisher = source.Publisher;
            PlaceOfPublication = source.PlaceOfPublication;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public string Name { get; set; }

        public string? Type { get; set; }

        public string? Publisher { get; set; }

        public string? PlaceOfPublication { get; set; }
    }
}
