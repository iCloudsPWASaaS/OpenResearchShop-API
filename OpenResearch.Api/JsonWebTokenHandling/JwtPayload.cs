using System.Text.Json.Serialization;

namespace OpenResearch.Api.JsonWebTokenHandling
{
    public class JwtPayload : JwtHeader
    {
        private long _expirationTime;
        private long _notValidBefore;
        private long _issuedAt;

        public long ExpirationTime => _expirationTime;

        public long NotValidBefore => _notValidBefore;

        public long IssuedAt => _issuedAt;

        [JsonPropertyName("iss")]
        public string Issuer { get; set; }

        [JsonPropertyName("sub")]
        public string Subject { get; set; }

        [JsonPropertyName("aud")]
        public string Audience { get; set; }

        [JsonPropertyName("exp")]
        public string ExpirationTimeString
        {
            get => _expirationTime.ToString();
            set => _expirationTime= long.Parse(value);
        }

        [JsonPropertyName("nbf")]
        public string NotValidBeforeString
        {
            get => _notValidBefore.ToString();
            set => _notValidBefore = long.Parse(value);
        }

        [JsonPropertyName("iat")]
        public string IssuedAtString
        {
            get => _issuedAt.ToString();
            set => _issuedAt = long.Parse(value);
        }

        [JsonPropertyName("jti")]
        public string JwtId { get; set; }
    }
}