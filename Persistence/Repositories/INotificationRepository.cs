using Common.DataTransferObjects;

namespace Persistence.Repositories
{
    public interface INotificationRepository
    {
        public Task CreateNotificationAsync(string notificationText, string? href, Guid userId);

        public Task CreateNotificationsAsync(string notificationText, string? href, IEnumerable<Guid> userIds);

        public Task CreateNotificationsAsync(IEnumerable<NotificationInput> notificationModels);

        public Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(Guid userId);

        public Task SetNotificationClickedAsync(Guid notificationId);
    }
}
