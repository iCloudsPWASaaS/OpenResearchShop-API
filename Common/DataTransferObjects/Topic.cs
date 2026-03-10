namespace Common.DataTransferObjects
{
    public class Topic : ObjectBase
    {
        public Topic(
            Guid id,
            DateTime createdAt,
            bool isDeleted,
            Discipline discipline,
            string topicName,
            string? description
        )
            : base(id, createdAt, isDeleted)
        {
            Discipline = discipline;
            TopicName = topicName;
            Description = description;
        }

        public Discipline Discipline { get; set; }

        public string TopicName { get; set; }

        public string? Description { get; set; }
    }
}
