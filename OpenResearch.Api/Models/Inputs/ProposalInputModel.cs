using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class ProposalInputModel
    {
        [JsonPropertyName("proposalId")]
        public Guid? ProposalId { get; set; }

        [JsonPropertyName("projectId")]
        public Guid ProjectId { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("summary")]
        public string Summary { get; set; }

        [JsonPropertyName("introduction")]
        public string? Introduction { get; set; }

        [JsonPropertyName("literatureReview")]
        public string? LiteratureReview { get; set; }

        [JsonPropertyName("aimsAndObjectives")]
        public string? AimsAndObjectives { get; set; }

        [JsonPropertyName("researchDesignAndMethods")]
        public string? ResearchDesignAndMethods { get; set; }

        [JsonPropertyName("ethicalConsiderations")]
        public string? EthicalConsiderations { get; set; }

        [JsonPropertyName("budget")]
        public int? Budget { get; set; }
    }
}
