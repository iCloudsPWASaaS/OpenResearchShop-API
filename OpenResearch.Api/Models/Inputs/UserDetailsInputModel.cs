using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class UserDetailsInputModel
    {
        [JsonPropertyName("userId")]
        public Guid UserId { get; set; }
        
        [JsonPropertyName("personalStatement")]
        public string? PersonalStatement { get; set; }

        [JsonPropertyName("organisationIds")]
        public List<Guid> OrganisationIds { get; set; }
        
        [JsonPropertyName("topicIds")]
        public List<Guid> TopicIds { get; set; }
        
        [JsonPropertyName("website")]
        public string Website { get; set; }
    }
}
