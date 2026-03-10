using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class ExperienceInputModel
    {
        [JsonPropertyName("userId")]
        public Guid UserId {get; set;}
        
        [JsonPropertyName("organisationId")]
        public Guid OrganisationId {get; set;}
        
        [JsonPropertyName("position")]
        public string Position {get; set;}
        
        [JsonPropertyName("startDate")]
        public DateTime StartDate {get; set;}
        
        [JsonPropertyName("endDate")]
        public DateTime? EndDate {get; set;}
        
        [JsonPropertyName("responsibilities")]
        public string? Responsibilities {get; set;}
        
        [JsonPropertyName("accomplishments")]
        public string? Accomplishments { get; set; }
    }
}
