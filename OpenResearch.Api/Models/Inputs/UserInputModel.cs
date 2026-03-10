using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class UserInputModel
    {
        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("familyName")]
        public string FamilyName { get; set; }

        [JsonPropertyName("givenName")]
        public string GivenName { get; set; }

        [JsonPropertyName("locale")]
        public string Locale { get; set; }

        [JsonPropertyName("pictureUrl")]
        public string PictureUrl { get; set; }
    }
}
