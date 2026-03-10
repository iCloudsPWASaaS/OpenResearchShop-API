using System.Text.Json.Serialization;

namespace OpenResearch.Api.JsonWebTokenHandling
{
    public class JwtHeader
    {
        [JsonPropertyName("typ")]
        public string TokenType { get; set; }

        [JsonPropertyName("alg")]
        public string Algorithm { get; set; }

        [JsonPropertyName("kid")]
        public string KeyId { get; set; }
    }
}
