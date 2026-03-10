using System.Net.Mail;
using Common.DataTransferObjects;
using Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ITransactionManager _transactionManager;

        public UserRepository(
            ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task<User> CreateUserAsync(
            string email,
            string familyName,
            string givenName,
            string? locale,
            string? pictureUrl,
            Guid walletId
        )
        {
            var openResearchContext = await _transactionManager.GetContext();

            var userDataEntity = new UserDataEntity
            {
                Email = email,
                FamilyName = familyName,
                GivenName = givenName,
                Locale = locale,
                PictureUrl = pictureUrl,
                WalletId = walletId
            };

            await openResearchContext.Users.AddAsync(userDataEntity);
            await openResearchContext.SaveChangesAsync();

            return await GetById(userDataEntity.Id);
        }

        public async Task<User> UpdateUserAsync(
            Guid id,
            string email,
            string familyName,
            string givenName,
            string? locale,
            string? pictureUrl)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var userDataEntity = await openResearchContext.Users
                .FirstOrDefaultAsync(u => u.Id == id);

            if (userDataEntity == null)
            {
                throw new DbUpdateException($"User with ID '{id}' does not exist");
            }

            openResearchContext.Update(userDataEntity);

            userDataEntity.Email = email;
            userDataEntity.FamilyName = familyName;
            userDataEntity.GivenName = givenName;
            userDataEntity.Locale = locale;
            userDataEntity.PictureUrl = pictureUrl;

            await openResearchContext.SaveChangesAsync();

            return await GetById(userDataEntity.Id);
        }

        public async Task<User> UpdateUserDetailsAsync(Guid userId, string? personalStatement, string website)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var userDataEntity = await openResearchContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (userDataEntity == null)
            {
                throw new DbUpdateException($"User with ID {userId} does not exist");
            }

            openResearchContext.Update(userDataEntity);

            userDataEntity.PersonalStatement = personalStatement;
            userDataEntity.Website = website;

            await openResearchContext.SaveChangesAsync();

            return await GetById(userDataEntity.Id);
        }

        public async Task<User> UpdateUserRefreshTokenAsync(Guid userId, string? refreshToken)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var userDataEntity = await openResearchContext.Users
                .FindAsync(userId);

            if (userDataEntity == null)
            {
                throw new DbUpdateException($"User with ID '{userId}' does not exist");
            }

            // As UpdateUserAsync will have already been called on login, we
            // need to remove the change tracking on the record so that
            // additional changes can be made.
            // The original changes will not be overwritten or lost as we
            // call SaveChangesAsync after each update.
            openResearchContext.ChangeTracker.Clear();

            openResearchContext.Update(userDataEntity);

            userDataEntity.RefreshToken = refreshToken;

            await openResearchContext.SaveChangesAsync();

            return await GetById(userDataEntity.Id);
        }

        public async Task<User> GetUserByEmailAsync(string emailAddress)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var userDataEntity = await openResearchContext.Users.FirstOrDefaultAsync(u => u.Email == emailAddress);
            if (userDataEntity == null)
            {
                throw new NotFoundException($"{nameof(User)} with email '{emailAddress}' not found");
            }

            return await GetById(userDataEntity.Id);
        }

        public async Task<User> GetUserByRefreshTokenAsync(string token)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var user = await openResearchContext.Users.FirstOrDefaultAsync(u => u.RefreshToken == token);
            if (user == null)
            {
                throw new NotFoundException($"{nameof(User)} with refresh token '{token}' not found");
            }

            return await GetById(user.Id);
        }

        public Task<User> GetUserByIdAsync(Guid userId, bool includeWallet = false)
        {
            return GetById(userId, includeWallet);
        }

        public async Task<IEnumerable<User>> GetUsersByIdsAsync(IEnumerable<Guid> userIds)
        {
            var users = await GetNonCyclicUsersByIdsAsync(userIds);
            return users.Select(UserDataEntity.Projection);
        }

        public async Task<IEnumerable<User>> GetUsersByTopicIdsAsync(IEnumerable<Guid> topicIds)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var users = await openResearchContext.UserTopics
                .Include(ut => ut.User)
                .Where(ut => topicIds.Contains(ut.TopicId) && ut.User != null)
                .ToListAsync();

            return users
                .DistinctBy(u => u.UserId)
                .Select(u => u.User!.ToCommonType());
        }

        public async Task<bool> UserExists(string email)
        {
            var openResearchContext = await _transactionManager.GetContext();
            return await openResearchContext.Users.AnyAsync(u => u.Email == email);
        }

        private async Task<User> GetById(Guid userId, bool includeWallet = false)
        {
            var users = await GetNonCyclicUsersByIdsAsync([userId], includeWallet);
            var user = users.FirstOrDefault();
            if (user == null)
            {
                throw new NotFoundException($"{nameof(User)} with ID '{userId}' does not exist");
            }

            return user.ToCommonType();
        }

        private async Task<IQueryable<UserDataEntity>> GetNonCyclicUsersByIdsAsync(IEnumerable<Guid> userIds, bool includeWallet = false)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var query = openResearchContext.Users
                .Include(u => u.ContactDetails)
                .Include(u => u.Experiences)
                    .ThenInclude(e => e.Organisation)
                .Include(u => u.Projects)
                .Include(u => u.Proposals)
                .Include(u => u.Publications)
                .Include(u => u.Qualifications)
                    .ThenInclude(q => q.Organisation)
                .Include(u => u.Suggestions)
                .Include(u => u.UserOrganisations)
                    .ThenInclude(uo => uo.Organisation)
                        .ThenInclude(o => o.OrganisationType)
                .Include(u => u.UserTopics)
                    .ThenInclude(ut => ut.Topic)
                    .ThenInclude(t => t.Discipline)
                .Where(x => !x.IsDeleted && userIds.Contains(x.Id));

            if (includeWallet)
            {
                query = query
                    .Include(u => u.Wallet)
                        .ThenInclude(w => w.JournalEntries);
            }

            var users = await query.ToListAsync();

            foreach (var user in users)
            {
                user.Organisations = user.UserOrganisations
                    .Where(uo => !uo.IsDeleted)
                    .Select(uo => uo.Organisation!)
                    .ToList();

                user.Topics = user.UserTopics
                    .Where(ut => !ut.IsDeleted)
                    .Select(ut => ut.Topic!)
                    .ToList();
            }

            return users.AsQueryable();
        }
    }
}
