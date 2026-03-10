using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface IUserRepository
    {
        public Task<User> CreateUserAsync(
            string email,
            string familyName,
            string givenName,
            string? locale,
            string? pictureUrl,
            Guid walletId
        );

        public Task<User> UpdateUserAsync(
            Guid id,
            string email,
            string familyName,
            string givenName,
            string? locale,
            string? pictureUrl
        );

        public Task<User> UpdateUserDetailsAsync(Guid userId, string? personalStatement, string website);

        public Task<User> UpdateUserRefreshTokenAsync(Guid userId, string? refreshToken);

        public Task<User> GetUserByEmailAsync(string email);

        public Task<User> GetUserByRefreshTokenAsync(string token);

        public Task<User> GetUserByIdAsync(Guid userId, bool includeWallet = false);

        public Task<IEnumerable<User>> GetUsersByIdsAsync(IEnumerable<Guid> userIds);

        public Task<bool> UserExists(string email);

        public Task<IEnumerable<User>> GetUsersByTopicIdsAsync(IEnumerable<Guid> topicIds);
    }
}