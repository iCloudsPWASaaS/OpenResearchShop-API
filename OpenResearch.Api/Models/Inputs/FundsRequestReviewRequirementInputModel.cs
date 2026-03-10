using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class FundsRequestReviewRequirementInputModel
    {
        [JsonPropertyName("id")]
        public Guid? Id { get; set; }

        [JsonPropertyName("description")]
        public required string Description { get; set; }

        [JsonPropertyName("isMet")]
        public bool IsMet { get; set; }
    }
}
