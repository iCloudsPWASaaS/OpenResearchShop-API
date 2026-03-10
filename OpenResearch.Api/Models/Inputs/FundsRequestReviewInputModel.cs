using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class FundsRequestReviewInputModel
    {
        [JsonPropertyName("id")]
        public Guid? Id { get; set; }

        [JsonPropertyName("fundsRequestId")]
        public Guid FundsRequestId { get; set; }

        [JsonPropertyName("releaseWithoutRequirements")]
        public bool ReleaseWithoutRequirements { get; set; }

        [JsonPropertyName("media")]
        public IEnumerable<MediumInputModel>? Media { get; set; }

        [JsonPropertyName("requirements")]
        public IEnumerable<FundsRequestReviewRequirementInputModel>? Requirements { get; set; }
    }
}
