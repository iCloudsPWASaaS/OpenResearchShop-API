namespace Common.DataTransferObjects
{
    public class Source : ObjectBase
    {
        public Source(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string name,
            string? type,
            string? publisher,
            string? placeOfPublication)
            : base(id, createdAt, isDeleted)
        {
            Name = name;
            Type = type;
            Publisher = publisher;
            PlaceOfPublication = placeOfPublication;
        }

        public string Name { get; set; }

        public string? Type { get; set; }

        public string? Publisher { get; set; }

        public string? PlaceOfPublication { get; set; }
    }
}
