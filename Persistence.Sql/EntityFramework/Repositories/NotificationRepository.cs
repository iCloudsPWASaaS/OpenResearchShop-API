using Common.DataTransferObjects;
using Microsoft.EntityFrameworkCore;
using Persistence.Repositories;
using Persistence.Sql.EntityFramework.Entities;

namespace Persistence.Sql.EntityFramework.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ITransactionManager _transactionManager;

        public NotificationRepository(ITransactionManager transactionManager)
        {
            _transactionManager = transactionManager;
        }

        public async Task CreateNotificationAsync(string notificationText, string? href, Guid userId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var notificationDataEntity = new NotificationDataEntity
            {
                NotificationText = notificationText,
                Href = href,
                UserId = userId
            };

            await openResearchContext.Notifications.AddAsync(notificationDataEntity);

            await openResearchContext.SaveChangesAsync();
        }

        public async Task CreateNotificationsAsync(string notificationText, string? href, IEnumerable<Guid> userIds)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var notificationDataEntities = userIds.Select(userId =>
                new NotificationDataEntity
                {
                    NotificationText = notificationText,
                    Href = href,
                    UserId = userId
                });

            await openResearchContext.Notifications.AddRangeAsync(notificationDataEntities);

            await openResearchContext.SaveChangesAsync();
        }

        public async Task CreateNotificationsAsync(IEnumerable<NotificationInput> newNotifications)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var notificationDataEntities = newNotifications.Select(notification => new NotificationDataEntity
            {
                NotificationText = notification.NotificationText,
                Href = notification.Href,
                UserId = notification.UserId
            });

            await openResearchContext.Notifications.AddRangeAsync(notificationDataEntities);

            await openResearchContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(Guid userId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var notifications = await openResearchContext.Notifications
                .Where(n => n.UserId == userId)
                .Select(n => n.ToCommonType())
                .ToListAsync();

            return notifications;
        }

        public async Task SetNotificationClickedAsync(Guid notificationId)
        {
            var openResearchContext = await _transactionManager.GetContext();

            var notificationDataEntity = await openResearchContext.Notifications
                .FindAsync(notificationId);

            if (notificationDataEntity == null)
            {
                throw new DbUpdateException($"Notification with ID '{notificationId}' does not exist");
            }

            openResearchContext.Notifications.Update(notificationDataEntity);

            notificationDataEntity.NotificationClickedAt = DateTime.UtcNow;

            await openResearchContext.SaveChangesAsync();
        }
    }
}
