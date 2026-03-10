namespace Common.DataTransferObjects
{
    public class NotificationInput
    {
        public NotificationInput(
            string notificationText,
            string? href,
            Guid userId
        )
        {
            NotificationText = notificationText;
            Href = href;
            UserId = userId;
        }

        public string NotificationText { get; set; }

        public string? Href { get; set; }

        public Guid UserId { get; set; }
    }
}
