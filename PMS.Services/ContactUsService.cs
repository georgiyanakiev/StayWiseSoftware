using System;
using System.IO;
using System.Net.Mail;
using System.Configuration;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace PMS.Services
{
    public class EmailService
    {
        private readonly Configuration configuration;
        private readonly Logger<EmailService> logger;

        public EmailService(Configuration configuration, Logger<EmailService> logger)
        {
            this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            if (string.IsNullOrEmpty(email)) throw new ArgumentNullException(nameof(email));
            if (string.IsNullOrEmpty(subject)) throw new ArgumentNullException(nameof(subject));
            if (string.IsNullOrEmpty(message)) throw new ArgumentNullException(nameof(message));

            try
            {
                var smtpClient = new SmtpClient(configuration["Email:SmtpServer"])
                {
                    Port = int.Parse(configuration["Email:SmtpPort"]),
                    Credentials = new System.Net.NetworkCredential(
                        configuration["Email:SmtpUsername"],
                        configuration["Email:SmtpPassword"]
                    ),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(configuration["Email:SmtpUsername"]),
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(email);

                await Task.Run(() => smtpClient.Send(mailMessage));
                logger.LogInformation($"Email successfully sent to {email}.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to send email to {email}.");
                throw new Exception($"Failed to send email to {email}.", ex);
            }
        }

        public async Task SendEmailWithTemplateAsync(string email, string subject, string templatePath, Dictionary<string, string> placeholders)
        {
            if (!File.Exists(templatePath))
                throw new FileNotFoundException("Email template not found.", templatePath);

            var template = File.ReadAllText(templatePath);
            foreach (var placeholder in placeholders)
            {
                template = template.Replace($"{{{{{placeholder.Key}}}}}", placeholder.Value);
            }

            await SendEmailAsync(email, subject, template);
        }
    }
}
