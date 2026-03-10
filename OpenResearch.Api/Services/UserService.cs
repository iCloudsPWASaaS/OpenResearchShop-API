using Common;
using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;
using OpenResearch.Api.Security;
using OpenResearch.Api.Services.Interfaces;
using OpenResearch.Api.Workflows;

namespace OpenResearch.Api.Services
{
    public class UserService : IUserService
    {
        private readonly EncryptionHandler _encryptionHandler;

        private readonly UserWorkflow _userWorkflow;
        private readonly WalletWorkflow _walletWorkflow;

        public UserService(
            EncryptionHandler encryptionHandler,
            UserWorkflow userWorkflow,
            WalletWorkflow walletWorkflow
        )
        {
            _encryptionHandler = encryptionHandler ?? throw new ArgumentNullException(nameof(encryptionHandler));
            _userWorkflow = userWorkflow ?? throw new ArgumentNullException(nameof(userWorkflow));
            _walletWorkflow = walletWorkflow ?? throw new ArgumentNullException(nameof(walletWorkflow));
        }

        public async Task<UserModel> CreateUserAsync(UserInputModel user)
        {
            var newUser = await _userWorkflow.CreateUserAsync(user);
            return new UserModel(newUser);
        }

        public async Task<UserModel> UpdateUserAsync(Guid userId, UserInputModel user)
        {
            var updatedUser = await _userWorkflow.UpdateUserAsync(userId, user);
            return new UserModel(updatedUser);
        }

        public async Task<UserModel> UpdateUserDetailsAsync(UserDetailsInputModel user)
        {
            var updatedUser = await _userWorkflow.UpdateUserDetailsAsync(user);
            return new UserModel(updatedUser);
        }

        public async Task<UserModel> UpdateUserRefreshTokenAsync(Guid userId, string? refreshToken)
        {
            var updatedUser = await _userWorkflow.UpdateUserRefreshTokenAsync(userId, refreshToken);
            return new UserModel(updatedUser);
        }

        public async Task<UserModel> GetUserByIdAsync(Guid userId, bool includeWallet = false)
        {
            var user = await _userWorkflow.GetUserByIdAsync(userId, includeWallet);
            return new UserModel(user);
        }

        public async Task<UserModel> GetUserByEmailAsync(string email)
        {
            var user = await _userWorkflow.GetUserByEmailAsync(email);
            return new UserModel(user);
        }

        public Task<bool> UserExists(string email)
        {
            return _userWorkflow.UserExists(email);
        }

        public async Task<ExperienceModel> CreateExperienceAsync(ExperienceInputModel experienceInputModel)
        {
            var experience = await _userWorkflow.CreateExperienceAsync(experienceInputModel);
            return new ExperienceModel(experience);
        }

        public async Task<QualificationModel> CreateQualificationAsync(QualificationInputModel qualificationInputModel)
        {
            var qualification = await _userWorkflow.CreateQualificationAsync(qualificationInputModel);
            return new QualificationModel(qualification);
        }

        public async Task<IEnumerable<JournalEntryModel>> AddFundsAsync(FundTransferInputModel addFundsModel)
        {
            var (debit, credit) = await _walletWorkflow.CreateJournalEntriesAsync(
                addFundsModel,
                Constants.JournalEntryDeposit,
                addFundsModel.Amount.ToString("C2")
            );
            return [new JournalEntryModel(debit), new JournalEntryModel(credit)];
        }

        public async Task<IEnumerable<NotificationModel>> GetNotificationsByUserIdAsync(Guid userId)
        {
            var notifications = await _userWorkflow.GetNotificationsByUserIdAsync(userId);
            return notifications.Select(n => new NotificationModel(n));
        }

        public async Task SetNotificationClickedAsync(Guid notificationId)
        {
            await _userWorkflow.SetNotificationClickedAsync(notificationId);
        }

    }
}
