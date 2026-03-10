using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class MediumInputModel
    {
        [JsonPropertyName("fileData")]
        public required string FileData { get; set; }
        
        [JsonPropertyName("fileName")]
        public required string FileName { get; set; }

        [JsonPropertyName("mimeType")]
        public required string MimeType { get; set; }
    }
}
