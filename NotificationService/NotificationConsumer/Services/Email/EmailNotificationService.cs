using NotificationConsumer.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;

namespace NotificationConsumer.Services
{
    public class EmailNotificationService : BaseNotificationConsumerService, IEmailNotificationService
    {
        private readonly SmtpSettings _smtpSettings;

        public EmailNotificationService(ILogger<EmailNotificationService> logger,
                                        IOptions<SmtpSettings> smtpOptions)
            : base(logger, "email.notification.queue", "notification.email")
        {
            _smtpSettings = smtpOptions.Value;
        }

        protected override async Task ProcessNotificationAsync(NotificationRequest notification)
        {
            await SendEmailAsync(notification);
        }

        public async Task SendEmailAsync(NotificationRequest notification)
        {
            try
            {
                _logger.LogInformation("Processing email notification for {Recipient}", notification.Recipient);


                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_smtpSettings.User, _smtpSettings.Password);

                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_smtpSettings.From));
                email.To.Add(MailboxAddress.Parse(notification.Recipient));
                email.Subject = notification.Subject;

                email.Body = new TextPart("html")
                {
                    Text = notification.Message
                };

                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation("Email notification sent successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email notification");
                throw; // Re-throw to trigger message requeue
            }
        }
    }
}
