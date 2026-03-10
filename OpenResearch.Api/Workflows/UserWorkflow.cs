using Common.DataTransferObjects;
using Common.Exceptions;
using OpenResearch.Api.JsonWebTokenHandling;
using OpenResearch.Api.Models.Inputs;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class UserWorkflow
    {
        private readonly ILogger<UserWorkflow> _logger;
        private readonly IUserRepository _userRepository;
        private readonly IJournalEntryRepository _journalEntryRepository;
        private readonly IExperienceRepository _experienceRepository;
        private readonly INotificationRepository _notificationRepository;
        private readonly IOrganisationRepository _organisationRepository;
        private readonly IQualificationRepository _qualificationRepository;
        private readonly ITopicRepository _topicRepository;
        private readonly IWalletRepository _walletRepository;

        public UserWorkflow(
            ILogger<UserWorkflow> logger,
            IUserRepository userRepository,
            IJournalEntryRepository journalEntryRepository,
            IExperienceRepository experienceRepository,
            INotificationRepository notificationRepository,
            IOrganisationRepository organisationRepository,
            IQualificationRepository qualificationRepository,
            ITopicRepository topicRepository,
            IWalletRepository walletRepository
        )
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _journalEntryRepository = journalEntryRepository ?? throw new ArgumentNullException(nameof(journalEntryRepository));
            _experienceRepository = experienceRepository ?? throw new ArgumentNullException(nameof(experienceRepository));
            _notificationRepository = notificationRepository ?? throw new ArgumentNullException(nameof(notificationRepository));
            _organisationRepository = organisationRepository ?? throw new ArgumentNullException(nameof(organisationRepository));
            _qualificationRepository = qualificationRepository ?? throw new ArgumentNullException(nameof(qualificationRepository));
            _topicRepository = topicRepository ?? throw new ArgumentNullException(nameof(topicRepository));
            _walletRepository = walletRepository ?? throw new ArgumentNullException(nameof(walletRepository));
        }

        public async Task<User> CreateUserAsync(UserInputModel user)
        {
            var wallet = await _walletRepository.CreateWalletAsync();

            return await _userRepository.CreateUserAsync(
                user.Email,
                user.FamilyName,
                user.GivenName,
                user.Locale,
                user.PictureUrl,
                wallet.Id);
        }

        public Task<User> UpdateUserAsync(Guid userId, UserInputModel user)
        {
            return _userRepository.UpdateUserAsync(
                userId,
                user.Email,
                user.FamilyName,
                user.GivenName,
                user.Locale,
                user.PictureUrl);
        }

        public async Task<User> UpdateUserDetailsAsync(UserDetailsInputModel userDetails)
        {
            await _organisationRepository.CreateUserOrganisationLinks(userDetails.UserId, userDetails.OrganisationIds);
            await _topicRepository.CreateUserTopicLinks(userDetails.UserId, userDetails.TopicIds);
            
            return await _userRepository.UpdateUserDetailsAsync(userDetails.UserId, userDetails.PersonalStatement, userDetails.Website);
        }

        public Task<User> UpdateUserRefreshTokenAsync(Guid userId, string? refreshToken)
        {
            return _userRepository.UpdateUserRefreshTokenAsync(userId, refreshToken);
        }

        public async Task<User> GetOrCreateUser(GoogleJwtPayload userDetails)
        {
            var userModel = new UserInputModel
            {
                Email = userDetails.Email,
                FamilyName = userDetails.FamilyName,
                GivenName = userDetails.GivenName,
                Locale = userDetails.Locale,
                PictureUrl = userDetails.Picture
            };

            User? user = null;

            try
            {
                user = await GetUserByEmailAsync(userDetails.Email);
                user = await UpdateUserAsync(user.Id, userModel);
            }
            catch (NotFoundException ex)
            {
                _logger.LogInformation(ex, "User not found; creating new user");
                user = await CreateUserAsync(userModel);
            }

            return user!;
        }

        public Task<User> GetUserByIdAsync(Guid userId, bool includeWallet = false)
        {
            return _userRepository.GetUserByIdAsync(userId, includeWallet);
        }

        public Task<User> GetUserByEmailAsync(string email)
        {
            return _userRepository.GetUserByEmailAsync(email);
        }

        public Task<User> GetUserByRefreshTokenAsync(string token)
        {
            return _userRepository.GetUserByRefreshTokenAsync(token);
        }

        public Task<bool> UserExists(string email)
        {
            return _userRepository.UserExists(email);
        }

        public async Task<bool> UserHasAmountAvailable(Guid userId, decimal amount)
        {
            var user = await _userRepository.GetUserByIdAsync(userId, includeWallet: true);
            if (user.Wallet == null)
            {
                throw new Exception($"{nameof(User)} with ID '{userId}' has no wallet");
            }

            var credit = user.Wallet.JournalEntries.Sum(je => je.CreditAmount);
            var debit = user.Wallet.JournalEntries.Sum(je => je.DebitAmount);
            var balance = credit - debit;

            return balance >= amount;
        }

        public Task<Experience> CreateExperienceAsync(ExperienceInputModel experienceInputModel)
        {
            return _experienceRepository.CreateExperienceAsync(
                experienceInputModel.Position,
                experienceInputModel.StartDate,
                experienceInputModel.EndDate,
                experienceInputModel.OrganisationId,
                experienceInputModel.Responsibilities,
                experienceInputModel.Accomplishments,
                experienceInputModel.UserId
            );
        }

        public Task<Qualification> CreateQualificationAsync(QualificationInputModel qualificationInputModel)
        {
            return _qualificationRepository.CreateQualificationAsync(
                qualificationInputModel.UserId,
                qualificationInputModel.OrganisationId,
                qualificationInputModel.Title,
                qualificationInputModel.YearObtained
            );
        }

        public async Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(Guid userId)
        {
            var notifications = await _notificationRepository.GetNotificationsByUserIdAsync(userId);
            return notifications.OrderByDescending(n => n.CreatedAt);
        }

        public async Task SetNotificationClickedAsync(Guid notificationId)
        {
            await _notificationRepository.SetNotificationClickedAsync(notificationId);
        }
    }
}
