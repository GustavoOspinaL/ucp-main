using NotificationConsumer.Models;

namespace NotificationConsumer.Services
{
    public interface ISMSNotificationService
    {
        Task SendSMSAsync(NotificationRequest notification);
    }
}