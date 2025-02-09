using System;
using MimeKit;
using PMS.Models;
using System.Web.Mvc;
using MailKit.Net.Smtp;
using MailKit.Security;
using System.Configuration;
using System.Threading.Tasks;

namespace PMS.Controllers
{
    public class SubscribeController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Index(ContactUsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var senderEmail = ConfigurationManager.AppSettings["SenderEmail"];
                var senderPassword = ConfigurationManager.AppSettings["SenderPassword"];
                var recipientEmail = ConfigurationManager.AppSettings["RecipientEmail"];
                var smtpHost = ConfigurationManager.AppSettings["SMTPHost"];
                var smtpPort = int.Parse(ConfigurationManager.AppSettings["SMTPPort"]);

                if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(senderPassword) ||
                    string.IsNullOrWhiteSpace(recipientEmail) || string.IsNullOrWhiteSpace(smtpHost))
                {
                    throw new InvalidOperationException("Email settings are not properly configured.");
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("PMS Contact Form", senderEmail));
                message.To.Add(new MailboxAddress("Recipient", recipientEmail));
                message.Subject = "Subscribe Form Submission";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                    <p>Email From: <strong>{model.Name}</strong> ({model.Email})</p>
                    <p><strong>Subject - Subscribe.</strong> {model.Subject}</p>
                    <p><strong>Message:</strong></p>
                    <p>{model.Message}</p>"
                };
                message.Body = bodyBuilder.ToMessageBody();

                using (var smtp = new SmtpClient())
                {
                    smtp.ServerCertificateValidationCallback = (s, c, h, e) => true; // Ignore SSL certificate errors
                    await smtp.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
                    await smtp.AuthenticateAsync(senderEmail, senderPassword);
                    await smtp.SendAsync(message);
                    await smtp.DisconnectAsync(true);
                }

                TempData["SuccessMessage"] = "\"Stay Ahead in Hotel Management! 🏨✨ Subscribe to our property management system for the latest news, updates, and exclusive offers. Don't miss out—join our community today!\"";
                return RedirectToAction("Index", "Home");
            }
            catch (SmtpCommandException smtpEx)
            {
                if (smtpEx.StatusCode == MailKit.Net.Smtp.SmtpStatusCode.AuthenticationRequired)
                {
                    ModelState.AddModelError("", "Invalid username or password. Check your SMTP credentials.");
                }
                else
                {
                    ModelState.AddModelError("", $"SMTP Error: {smtpEx.Message}");
                }
            }
            catch (SmtpProtocolException smtpEx)
            {
                ModelState.AddModelError("", $"SMTP Protocol Error: {smtpEx.Message}");
            }
            catch (InvalidOperationException invOpEx)
            {
                ModelState.AddModelError("", $"Configuration Error: {invOpEx.Message}");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
            }

            return View(model);
        }
    }
}
