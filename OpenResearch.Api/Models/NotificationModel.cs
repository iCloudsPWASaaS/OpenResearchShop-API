using Common.DataTransferObjects;

namespace OpenResearch.Api.Models
{
    public class NotificationModel
    {
        public NotificationModel(Notification notification)
        {
            Id = notification.Id;
            CreatedAt = notification.CreatedAt;
            IsDeleted = notification.IsDeleted;
            NotificationText = notification.NotificationText;
            Href = notification.Href;
            NotificationClickedAt = notification.NotificationClickedAt;
            User = notification.User != null 
                ? new UserModel(notification.User) 
                : null;
        }

        public Guid Id { get; }

        public DateTime CreatedAt { get; }

        public bool IsDeleted { get; }

        public string NotificationText { get; }

        public string? Href { get; }

        public DateTime? NotificationClickedAt { get; }

        public UserModel? User { get; }
    }
}
