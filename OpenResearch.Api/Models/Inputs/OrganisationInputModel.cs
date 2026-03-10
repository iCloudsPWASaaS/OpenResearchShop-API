using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class OrganisationInputModel
    {
        [JsonPropertyName("name")]
        public string Name {get; set;}

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("Website")]
        public string? Website { get; set; }

        [JsonPropertyName("isPartnered")]
        public bool IsPartnered { get; set; }

        [JsonPropertyName("organisationTypeId")]
        public Guid? OrganisationTypeId { get; set; }
    }
}
