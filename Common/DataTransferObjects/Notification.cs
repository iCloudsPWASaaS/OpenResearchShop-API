namespace Common.DataTransferObjects
{
    public class Notification : ObjectBase
    {
        public Notification(
            Guid id, 
            DateTime createdAt, 
            bool isDeleted,
            string notificationText,
            string? href,
            DateTime? notificationClickedAt,
            User? user)
            : base(id, createdAt, isDeleted)
        {
            NotificationText = notificationText;
            Href = href;
            NotificationClickedAt = notificationClickedAt;
            User = user;
        }

        public string NotificationText { get; set; }

        public string? Href { get; set; }

        public DateTime? NotificationClickedAt { get; set; }

        public User? User { get; set; }
    }
}
