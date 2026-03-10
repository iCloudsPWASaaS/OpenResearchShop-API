using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class SuggestionInputModel
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("summary")]
        public string Summary { get; set; }

        [JsonPropertyName("topicIds")]
        public List<Guid> TopicIds { get; set; }
    }
}
