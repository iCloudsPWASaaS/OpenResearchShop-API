using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class TopicModel
    {
        public TopicModel(Topic topic) 
        { 
            Id = topic.Id;
            CreatedAt = topic.CreatedAt;
            Discipline = new DisciplineModel(topic.Discipline);
            TopicName = topic.TopicName;
            Description = topic.Description;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public DisciplineModel Discipline { get; }

        public string TopicName { get; }
        
        public string? Description { get; }
    }
}
