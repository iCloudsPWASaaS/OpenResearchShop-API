using System.Text.Json;

namespace OpenResearch.Api.JsonWebTokenHandling
{
    public class GoogleTokenHandler
    {
        private const string _googleTokenValidationUrl = "https://oauth2.googleapis.com/tokeninfo?id_token={0}";
        
        private readonly ILogger<GoogleTokenHandler> _logger;
        private readonly string _googleClientId;
        private readonly HttpClient _httpClient;

        public GoogleTokenHandler(ILogger<GoogleTokenHandler> logger, string googleClientId, HttpClient httpClient)
        {
            _logger = logger;
            _googleClientId = googleClientId;
            _httpClient = httpClient;
        }

        public async Task<GoogleJwtPayload?> GetUserDetailsFromGoogleAsync(string token)
        {
            var tokenInfoUrl = string.Format(_googleTokenValidationUrl, token);

            try
            {
                var response = await _httpClient.GetAsync(tokenInfoUrl);

                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<GoogleJwtPayload>(responseContent);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error occurred while validating Google JWT");
                throw new Exception("Decoding Google JWT was unsuccessful; the token may be invalid", ex);
            }
        }

        public bool AreUserDetailsValid(GoogleJwtPayload userDetails)
        {
            if (userDetails == null)
            {
                return false;
            }

            return userDetails.Audience == _googleClientId;
        }
    }
}
