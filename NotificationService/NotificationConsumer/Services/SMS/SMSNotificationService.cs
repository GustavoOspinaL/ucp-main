using NotificationConsumer.Models;

namespace NotificationConsumer.Services
{

    public class SMSNotificationService : BaseNotificationConsumerService, ISMSNotificationService
    {
        public SMSNotificationService(ILogger<SMSNotificationService> logger)
        : base(logger, "sms.notification.queue", "notification.sms")
        {
        }

        protected override async Task ProcessNotificationAsync(NotificationRequest notification)
        {
            await SendSMSAsync(notification);
        }

        public async Task SendSMSAsync(NotificationRequest notification)
        {
            try
            {
                _logger.LogInformation("Processing SMS notification for {Recipient}", notification.Recipient);

                // Simulate email sending delay
                await Task.Delay(1000);

                // Here you would integrate with your actual email service (SendGrid, SMTP, etc.)
                _logger.LogInformation("SMS SENT: To={Recipient}, Subject={Subject}, Message={Message}",
                    notification.Recipient, notification.Subject, notification.Message);

                // You could also store the result in a database, send to monitoring, etc.
                _logger.LogInformation("SMS notification sent successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send SMS notification");
                throw; // Re-throw to trigger message requeue
            }
        }
    }
}