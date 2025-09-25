namespace NotificationConsumer.Models
{
    public class NotificationRequest
    {
        public string Type { get; set; } = string.Empty;
        public string Recipient { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}
