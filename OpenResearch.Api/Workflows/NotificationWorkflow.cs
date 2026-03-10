using Common;
using Common.DataTransferObjects;
using Common.Enums;
using Persistence.Repositories;

namespace OpenResearch.Api.Workflows
{
    public class NotificationWorkflow
    {
        private readonly IUserRepository _userRepository;
        private readonly INotificationRepository _notificationRepository;
        public NotificationWorkflow(IUserRepository userRepository, INotificationRepository notificationRepository) 
        {
            _userRepository = userRepository;
            _notificationRepository = notificationRepository;
        }

        public Task CreateNotificationAsync(string notificationText, string? href, Guid userId)
        {
            return _notificationRepository.CreateNotificationAsync(notificationText, href, userId);
        }

        public Task CreateNotificationsAsync(string notificationText, string? href, IEnumerable<Guid> userIds)
        {
            return _notificationRepository.CreateNotificationsAsync(notificationText, href, userIds);
        }

        public async Task CreateTopicNotificationsAsync(
            EntityTypeEnum entityType,
            Guid entityId,
            string entityName,
            IEnumerable<Guid> topicIds,
            Guid creatorId)
        {
            var creator = await _userRepository.GetUserByIdAsync(creatorId);
            var users = await _userRepository.GetUsersByTopicIdsAsync(topicIds);
            users = users.Where(u => u.Id != creator.Id);

            var notificationFormatString = entityType switch
            {
                EntityTypeEnum.PROJECT => Constants.NewProjectNotification,
                EntityTypeEnum.SUGGESTION => Constants.NewSuggestionNotification,
                _ => throw new NotImplementedException()
            };  

            var notificationBaseUrl = entityType switch
            {
                EntityTypeEnum.PROJECT => "/project",
                EntityTypeEnum.SUGGESTION => "/suggestion",
                _ => throw new NotImplementedException()
            };

            var notifications = users.Select(user => new NotificationInput
            (
                string.Format(notificationFormatString, $"{creator.GivenName} {creator.FamilyName}", entityName),
                $"{notificationBaseUrl}/{entityId}",
                user.Id
            ));

            await _notificationRepository.CreateNotificationsAsync(notifications);
        }
    }
}
