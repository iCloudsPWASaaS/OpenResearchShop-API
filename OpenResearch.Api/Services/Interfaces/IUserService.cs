using OpenResearch.Api.Models;
using OpenResearch.Api.Models.Inputs;

namespace OpenResearch.Api.Services.Interfaces
{
    public interface IUserService
    {
        public Task<UserModel> CreateUserAsync(UserInputModel user);

        public Task<UserModel> UpdateUserAsync(Guid userId, UserInputModel user);
        
        public Task<UserModel> UpdateUserDetailsAsync(UserDetailsInputModel user);

        public Task<UserModel> UpdateUserRefreshTokenAsync(Guid userId, string? refreshToken);

        public Task<UserModel> GetUserByIdAsync(Guid userId, bool includeWallet = false);
        
        public Task<UserModel> GetUserByEmailAsync(string email);

        public Task<bool> UserExists(string email);

        public Task<IEnumerable<JournalEntryModel>> AddFundsAsync(FundTransferInputModel addFundsModel);

        public Task<ExperienceModel> CreateExperienceAsync(ExperienceInputModel experienceInputModel);

        public Task<QualificationModel> CreateQualificationAsync(QualificationInputModel qualificationInputModel);

        public Task<IEnumerable<NotificationModel>> GetNotificationsByUserIdAsync(Guid userId);
        
        public Task SetNotificationClickedAsync(Guid notificationId);
    }
}
