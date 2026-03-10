using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class FundsRequestInputModel
    {
        [JsonPropertyName("proposalId")]
        public Guid ProposalId { get; set; }

        [JsonPropertyName("amountRequested")]
        public int AmountRequested { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }
}
