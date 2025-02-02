using System;
using PMS.Data;
using System.Net;
using PMS.Models;
using System.Web.Mvc;
using System.Net.Mail;

namespace PMS.Controllers
{
    public class BookADemoController : Controller
    {
        private readonly PMSContext _dbContext;

        public BookADemoController()
        {
            _dbContext = new PMSContext(); // Initialize the database context
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ContactUsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Please fill out all required fields.";
                return View(model);
            }

            try
            {
                // Save the demo request to the database
                var demoRequest = new DemoRequest
                {
                    Name = model.Name,
                    Email = model.Email,
                    Subject = model.Subject,
                    Message = model.Message,
                    RequestedAt = DateTime.UtcNow
                };

                _dbContext.DemoRequests.Add(demoRequest);
                _dbContext.SaveChanges();

                // Get email credentials from configuration
                var senderEmail = System.Configuration.ConfigurationManager.AppSettings["SenderEmail"];
                var senderPassword = System.Configuration.ConfigurationManager.AppSettings["SenderPassword"];

                if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(senderPassword))
                {
                    throw new InvalidOperationException("Email credentials are not properly configured.");
                }

                // Configure and send the email
                using (var smtpClient = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtpClient.EnableSsl = true;
                    smtpClient.Credentials = new NetworkCredential(senderEmail, senderPassword);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(senderEmail, "Demo Request"),
                        Subject = string.IsNullOrWhiteSpace(model.Subject) ? "New Demo Request" : model.Subject,
                        Body = $@"You have a new demo request:
                                Name: {model.Name}
                                Email: {model.Email}
                                Message: {model.Message}",
                        IsBodyHtml = false
                    };

                    mailMessage.To.Add("g.yanakiev@yahoo.com"); // Change to your recipient email

                    smtpClient.Send(mailMessage);
                }

                ViewBag.SuccessMessage = "Your demo request has been sent successfully!";
                return View();
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                System.Diagnostics.Debug.WriteLine($"Exception: {ex}");

                ViewBag.ErrorMessage = $"An error occurred while processing your request: {ex.Message}";
                return View(model);
            }
        }
    }
}
