using System.Text.Json.Serialization;

namespace OpenResearch.Api.JsonWebTokenHandling
{
    public class GoogleJwtPayload : JwtPayload
    {
        private bool _isEmailVerified;

        public bool IsEmailVerified => _isEmailVerified;

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("email_verified")]
        public string IsEmailVerifiedString
        {
            get => _isEmailVerified.ToString();
            set => _isEmailVerified = bool.Parse(value);
        }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("picture")]
        public string Picture { get; set; }

        [JsonPropertyName("given_name")]
        public string GivenName { get; set; }

        [JsonPropertyName("family_name")]
        public string FamilyName { get; set; }

        [JsonPropertyName("locale")]
        public string Locale { get; set; }
    }
}
