using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class FundTransferInputModel
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("userId")]
        public Guid UserId { get; set; }

        [JsonPropertyName("fromWalletId")]
        public Guid FromWalletId { get; set; }

        [JsonPropertyName("toWalletId")]
        public Guid ToWalletId { get; set; }

        [JsonPropertyName("projectId")]
        public Guid? ProjectId { get; set; }

        [JsonPropertyName("proposalId")]
        public Guid? ProposalId { get; set; }
    }
}
