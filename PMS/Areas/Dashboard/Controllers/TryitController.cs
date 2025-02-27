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
    public class TryItController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.Title = "Try It";
            var model = new ContactUsViewModel(); // Initialize the model
            return View(model); // Pass the model to the view           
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
                message.Subject = "Try It Form Submission";

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = $@"
                    <p>Email From: <strong>{model.Name}</strong> ({model.Email})</p>
                    <p><strong>Subject - Try It.</strong> {model.Subject}</p>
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

                TempData["SuccessMessage"] = "\"Try Our propert management system for Free! 🚀 Experience seamless hotel management with our cutting-edge property management system. Sign up today and let us know what you think!\"\r\n                Suggest a problem, and we will solve it together.";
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
