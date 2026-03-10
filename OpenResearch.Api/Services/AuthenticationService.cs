using Common.DataTransferObjects;
using OpenResearch.Api.JsonWebTokenHandling;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;
using Persistence.Sql;

namespace OpenResearch.Api.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ILogger<AuthenticationService> _logger;
        private readonly ITransactionManager _transactionManager;
        private readonly GoogleTokenHandler _googleTokenHandler;
        private readonly OpenResearchShopTokenProvider _openResearchShopTokenProvider;
        private readonly UserWorkflow _userWorkflow;

        public AuthenticationService(
            ILogger<AuthenticationService> logger,
            ITransactionManager transactionManager,
            GoogleTokenHandler googleTokenHandler,
            OpenResearchShopTokenProvider openResearchShopTokenProvider,
            UserWorkflow userWorkflow
        )
        {
            _logger = logger;
            _transactionManager = transactionManager;
            _googleTokenHandler = googleTokenHandler;
            _openResearchShopTokenProvider = openResearchShopTokenProvider;
            _userWorkflow = userWorkflow;
        }

        public async Task<JsonWebTokensModel?> Login(JsonWebTokenInputModel inputModel)
        {
            JsonWebTokensModel? tokens = null;

            try
            {
                await _transactionManager.BeginTransactionAsync();
                var userDetails = await ValidateUserDetails(inputModel.Token);
                var user = await _userWorkflow.GetOrCreateUser(userDetails);
                tokens = await GenerateTokensAndUpdateUser(user);
                await _transactionManager.CommitTransactionAsync();
            }
            catch
            {
                await _transactionManager.RollbackTransactionAsync();
                throw new InvalidOperationException("Failed to log in");
            }
                
            return tokens;
        }

        public async Task<JsonWebTokensModel?> RefreshToken(JsonWebTokenInputModel inputModel)
        {
            JsonWebTokensModel? tokens = null;

            try
            {
                await _transactionManager.BeginTransactionAsync();
                var user = await _userWorkflow.GetUserByRefreshTokenAsync(inputModel.Token);
                tokens = await GenerateTokensAndUpdateUser(user);
                await _transactionManager.CommitTransactionAsync();
            }
            catch (Exception e)
            {
                await _transactionManager.RollbackTransactionAsync();
                throw new InvalidOperationException("Failed to refresh token", e);
            }

            return tokens;
        }

        private async Task<GoogleJwtPayload> ValidateUserDetails(string token)
        {
            var userDetails = await _googleTokenHandler.GetUserDetailsFromGoogleAsync(token);
            if (userDetails == null || !_googleTokenHandler.AreUserDetailsValid(userDetails))
            {
                throw new ArgumentException("Invalid token");
            }

            return userDetails;
        }

        private async Task<JsonWebTokensModel> GenerateTokensAndUpdateUser(User user)
        {
            var tokensModel = _openResearchShopTokenProvider.GenerateTokens(user);

            user = await _userWorkflow.UpdateUserRefreshTokenAsync(user.Id, tokensModel.RefreshToken);

            return tokensModel;
        }
    }
}
