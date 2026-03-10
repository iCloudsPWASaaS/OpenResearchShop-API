namespace Common.DataTransferObjects
{
    public class Qualification : ObjectBase
    {
        public Qualification(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            string title,
            Organisation? organisation,
            string yearObtained)
            : base(id, createdAt, isDeleted)
        {
            Title = title;
            YearObtained = yearObtained;
            Organisation = organisation;
        }

        public string Title { get; }

        public string YearObtained { get; }

        public Organisation? Organisation { get; }
    }
}
