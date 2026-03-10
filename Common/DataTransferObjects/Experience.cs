namespace Common.DataTransferObjects
{
    public class Experience : ObjectBase
    {
        public Experience(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            Organisation? organisation,
            string position,
            DateTime startDate,
            DateTime? endDate,
            string? responsibilities,
            string? accomplishments)
            : base(id, createdAt, isDeleted)
        {
            Organisation = organisation;
            Position = position;
            StartDate = startDate;
            EndDate = endDate;
            Responsibilities = responsibilities;
            Accomplishments = accomplishments;
        }

        public Organisation? Organisation { get; }

        public string Position { get; }

        public DateTime StartDate { get; }

        public DateTime? EndDate { get; }

        public string? Responsibilities { get; }

        public string? Accomplishments { get; }
    }
}
