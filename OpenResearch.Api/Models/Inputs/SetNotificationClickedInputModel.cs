using System.Text.Json.Serialization;

namespace OpenResearch.Api.Models.Inputs
{
    public class SetNotificationClickedInputModel
    {
        [JsonPropertyName("notificationId")]
        public Guid NotificationId { get; set; }
    }
}
