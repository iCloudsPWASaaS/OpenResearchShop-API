using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Common.DataTransferObjects;
using Microsoft.IdentityModel.Tokens;
using OpenResearch.Api.Models;

namespace OpenResearch.Api.JsonWebTokenHandling
{
    public class OpenResearchShopTokenProvider
    {
        public const string Issuer = "https://openresearch.shop";
        public const string Audience = "Open Research Shop Users";

        private readonly ILogger<OpenResearchShopTokenProvider> _logger;
        private readonly JwtSecurityTokenHandler _handler;
        private readonly string _secretKey;

        public OpenResearchShopTokenProvider(ILogger<OpenResearchShopTokenProvider> logger, string secretKey)
        {
            _logger = logger;
            _handler = new JwtSecurityTokenHandler();
            _secretKey = secretKey;
        }

        public JsonWebTokensModel GenerateTokens(User user)
        {
            return new JsonWebTokensModel
            {
                AccessToken = GenerateJwtToken(user),
                RefreshToken = GenerateRefreshToken(),
                RefreshTokenExpiration = DateTime.Now.AddHours(4)
            };
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Iss, Issuer),
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Nbf, new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds().ToString()),
                new(JwtRegisteredClaimNames.GivenName, user.GivenName),
                new(JwtRegisteredClaimNames.FamilyName, user.FamilyName),
                new("picture", user.PictureUrl ?? ""),
                new("locale", user.Locale ?? "")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var accessToken = new JwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: credentials);

            return _handler.WriteToken(accessToken);
        }

        private string GenerateRefreshToken()
        {
            var bytes = new byte[128];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
