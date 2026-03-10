using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class PaperInputModel
    {
        [JsonPropertyName("projectId")]
        public Guid ProjectId { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("abstract")]
        public string Abstract { get; set; }

        [JsonPropertyName("fileName")]
        public string? FileName { get; set; }

        [JsonPropertyName("fileMimeType")]
        public string? FileMimeType { get; set; }

        [JsonPropertyName("fileContent")]
        public string? FileContent { get; set; }
    }
}
