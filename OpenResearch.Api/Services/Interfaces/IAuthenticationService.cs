using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface IAuthenticationService
    {
        public Task<JsonWebTokensModel?> Login(JsonWebTokenInputModel inputModel);

        public Task<JsonWebTokensModel?> RefreshToken(JsonWebTokenInputModel inputModel);
    }
}