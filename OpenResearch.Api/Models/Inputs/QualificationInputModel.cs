using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class QualificationInputModel
    {
        [JsonPropertyName("userId")]
        public Guid UserId { get; set; }

        [JsonPropertyName("organisationId")]
        public Guid OrganisationId { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("yearObtained")]
        public string YearObtained { get; set; }
    }
}
