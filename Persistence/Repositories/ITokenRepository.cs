using Common.DataTransferObjects;
using Common.Enums;

namespace Persistence.Repositories
{
    public interface ITokenRepository
    {
        public Task<Token> CreateTokenAsync(
            Guid ownerUserId,
            TokenTypeEnum tokenTypeId,
            Guid? parentTokenId,
            Guid? paperId,
            Guid? projectId,
            Guid? suggestionId
        );

        public Task<IEnumerable<Token>> GetTokensAsync(
            Guid? userId = null
,
            bool includeDeleted = false);

        public Task<IEnumerable<Token>> GetTokensByProjectIdAsync(
            Guid projectId,
            bool includeDeleted = false
        );

    }
}
