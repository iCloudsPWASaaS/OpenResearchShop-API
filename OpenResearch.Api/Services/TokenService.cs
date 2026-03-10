using OpenResearch.Api.Models;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;

namespace OpenResearch.Api.Services
{
    public class TokenService : ITokenService
    {
        private readonly TokenWorkflow _tokenWorkflow;

        public TokenService(TokenWorkflow tokenWorkflow)
        {
            _tokenWorkflow = tokenWorkflow;
        }

        public async Task<IEnumerable<TokenModel>> GetTokensAsync(Guid? userId = null)
        {
            var tokens = await _tokenWorkflow.GetTokensAsync(userId);
            
            return tokens.Select(t => new TokenModel(t));
        }
    }
}
