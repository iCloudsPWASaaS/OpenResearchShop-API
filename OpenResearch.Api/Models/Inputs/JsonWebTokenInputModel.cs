using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class JsonWebTokenInputModel
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = default!;
    }
}
