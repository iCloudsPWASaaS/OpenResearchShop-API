using OpenResearch.Api.Models;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface ITokenService
    {
        Task<IEnumerable<TokenModel>> GetTokensAsync(Guid? userId = null);
    }
}