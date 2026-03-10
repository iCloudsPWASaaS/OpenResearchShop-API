using Common.DataTransferObjects;
using OpenResearch.Api.Models.Inputs;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class TokenWorkflow : WorkflowBase<Token>
    {
        private readonly ITokenRepository _tokenRepository;

        public TokenWorkflow(ITokenRepository tokenRepository)
        {
            _tokenRepository = tokenRepository ?? throw new ArgumentNullException(nameof(tokenRepository));
        }

        public async Task MintTokensAsync(IEnumerable<TokenInputModel> tokenModels)
        {
            foreach (var tokenModel in tokenModels)
            {
                await MintTokenAsync(tokenModel);
            }
        }

        private async Task MintTokenAsync(TokenInputModel tokenModel)
        {
            await _tokenRepository.CreateTokenAsync(
                tokenModel.OwnerUserId,
                tokenModel.TokenType,
                tokenModel.ParentTokenId,
                tokenModel.PaperId,
                tokenModel.ProjectId,
                tokenModel.SuggestionId
            );
        }

        public Task<IEnumerable<Token>> GetTokensAsync(Guid? userId = null)
        {
            return _tokenRepository.GetTokensAsync(userId, false);
        }

        public Task<IEnumerable<Token>> GetTokensByProjectIdAsync(Guid projectId)
        {
            return _tokenRepository.GetTokensByProjectIdAsync(projectId);
        }
    }
}
