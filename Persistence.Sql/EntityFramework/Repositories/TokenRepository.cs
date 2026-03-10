using Common.DataTransferObjects;
using Common.Enums;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class TokenRepository: ITokenRepository
    {
        private readonly ITransactionManager _transactionManager;

        public TokenRepository(ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<Token> CreateTokenAsync(
            Guid userId,
            TokenTypeEnum tokenType,
            Guid? parentTokenId,
            Guid? paperId,
            Guid? projectId,
            Guid? suggestionId
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var tokenTypeId = await GetTokenTypeId(tokenType);

            var existingToken = await openResearchContext.Tokens
                .Where(t => t.UserId == userId &&
                               t.TokenTypeId == tokenTypeId &&
                               t.PaperId == paperId &&
                               t.ProjectId == projectId &&
                               t.SuggestionId == suggestionId)
                .FirstOrDefaultAsync();

            if (existingToken is not null)
            {
                return await GetById(existingToken.Id);
            }

            var tokenDataEntity = new TokenDataEntity
            {
                UserId = userId,
                TokenTypeId = tokenTypeId,
                ParentTokenId = parentTokenId,
                PaperId = paperId,
                ProjectId = projectId,
                SuggestionId = suggestionId
            };

            await openResearchContext.Tokens.AddAsync(tokenDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(tokenDataEntity.Id);
        }

        public async Task<IEnumerable<Token>> GetTokensAsync(Guid? userId = null, bool includeDeleted = false)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Tokens
                .Where(x => includeDeleted || !x.IsDeleted)
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query
                    .Where(x => x.UserId == userId.Value);
            }

            var tokenIds = await query
                .Select(token => token.Id)
                .ToListAsync();

            var tokens = await GetByIdsAsync(tokenIds);

            return tokens.Select(token => token.ToCommonType());
        }

        public async Task<IEnumerable<Token>> GetTokensByProjectIdAsync(Guid projectId, bool includeDeleted = false)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var tokenIds = await openResearchContext.Tokens
                .Where(x => includeDeleted || !x.IsDeleted)
                .Where(x => x.ProjectId == projectId)
                .Select(token => token.Id)
                .ToListAsync();

            var tokens = await GetByIdsAsync(tokenIds);

            return tokens.Select(token => token.ToCommonType());
        }

        private async Task<Guid> GetTokenTypeId(TokenTypeEnum tokenTypeValue)
        {
            var name = Enum.GetNames(typeof(TokenTypeEnum)).FirstOrDefault(x => x == tokenTypeValue.ToString());
            if (name is null)
            {
                throw new ArgumentOutOfRangeException($"Token type {tokenTypeValue} is invalid");
            }

            var openResearchContext = await _transactionManager.GetContext();

            var tokenType = await openResearchContext.TokenTypes
                .Where(x => x.Name == name)
                .Select(TokenTypeDataEntity.Projection)
                .FirstOrDefaultAsync();

            return tokenType == null 
                ? throw new NotFoundException($"Token type '{name}' not found in database") 
                : tokenType.Id;
        }

        private async Task<Token> GetById(Guid tokenId)
        {
            var tokens = await GetByIdsAsync([tokenId]);
            var token = tokens.FirstOrDefault();
            if (token == null)
            {
                throw new NotFoundException($"{nameof(Token)} with ID '{tokenId}' not found");
            }

            return token.ToCommonType();
        }

        private async Task<IQueryable<TokenDataEntity>> GetByIdsAsync(IReadOnlyCollection<Guid> tokenIds, bool includeDeleted = false)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Tokens
                .Where(x => includeDeleted || !x.IsDeleted)
                .Where(x => tokenIds.Contains(x.Id))
                .Include(x => x.Project)
                .Include(x => x.TokenType)
                .Include(x => x.User);

            var tokens = await query.ToListAsync();

            return tokens.AsQueryable();
        }
    }
}
