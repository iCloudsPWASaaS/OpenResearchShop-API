using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class ProjectInputModel
    {
        [JsonPropertyName("projectId")]
        public Guid? ProjectId { get; set; }
        
        [JsonPropertyName("suggestionId")]
        public Guid? SuggestionId { get; set; }

        [JsonPropertyName("isOpenAccess")]
        public bool IsOpenAccess { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("summary")]
        public string Summary { get; set; }

        [JsonPropertyName("topicIds")]
        public IEnumerable<Guid> TopicIds { get; set; }
    }
}
