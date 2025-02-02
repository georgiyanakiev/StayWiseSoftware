using System;
using PMS.Data;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using System.Collections.Generic;
using PMS.Areas.Dashboard.ViewModels;

namespace PMS.Areas.Dashboard.Controllers
{
    public class ReservationsController : Controller
    {
        ReservationPackagesService reservationPackagesService = new ReservationPackagesService();
        ReservationsService reservationsService = new ReservationsService();

        private void SendReservationConfirmationEmail(Reservation reservation)
        {
            var message = new System.Net.Mail.MailMessage();
            message.From = new System.Net.Mail.MailAddress("yanakievmotivation@gmail.com");
            message.To.Add(new System.Net.Mail.MailAddress(reservation.Email)); // Assuming Account holds the email
            message.Subject = "Reservation Confirmation";
            message.Body = $"Dear {reservation.Name},\n\n" +
                           $"Thank you for your reservation!\n" +
                           $"Reservation Number: {reservation.ReservationNumber}\n" +
                           $"Check-in Date: {reservation.CheckInDate}\n" +
                           $"Check-out Date: {reservation.CheckOutDate}\n" +
                           $"Phone Number: {reservation.PhoneNumber}\n" +
                           $"Email: {reservation.Email}\n" +
                           $"Total Amount: {reservation.TotalAmount}\n\n" +
                           $"We look forward to welcoming you!\n\n" +
                           $"Best regards,\n" +
                           $"Your Hotel Team";
            message.IsBodyHtml = false; // Set to true if you are sending HTML emails

            using (var smtpClient = new System.Net.Mail.SmtpClient())
            {
                smtpClient.Send(message);
            }
        }


        public ActionResult Index(string searchTerm, int? reservationPackageID, int? page)
        {
            int recordSize = 8;
            page = page ?? 1;

            ReservationViewModels model = new ReservationViewModels();

            model.SearchTerm = searchTerm;
            model.ReservationPackageID = reservationPackageID;
            model.ReservationPackages = reservationPackagesService.GetAllReservationPackages();

            model.Reservations = reservationsService.SearchReservations(searchTerm, reservationPackageID, page.Value, recordSize);
            var totalRecords = reservationsService.SearchReservationsCount(searchTerm, reservationPackageID);

            model.Pager = new Pager(totalRecords, page, recordSize);

            return View(model);
        }

        [HttpGet]
        public ActionResult Action(int? ID)
        {
            ReservationActionModel model = new ReservationActionModel();

            if (ID.HasValue)
            {
                var reservation = reservationsService.GetReservationByID(ID.Value);

                model.ID = reservation.ID;
                model.ReservationPackageID = reservation.ReservationPackageID;
                model.ReservationNumber = reservation.ReservationNumber;
                model.RoomNumber = reservation.RoomNumber;
                model.Account = reservation.Account;
                model.LengthOfStay = reservation.LengthOfStay;
                model.FeePerNight = reservation.FeePerNight;
                model.Adults = reservation.Adults;
                model.Children = reservation.Children;
                model.TotalAmount = reservation.TotalAmount;
                model.Source = reservation.Source;
                model.ReservationStatus = reservation.ReservationStatus;
                model.Name = reservation.Name;
                model.Description = reservation.Description;
                model.CheckInDate = reservation.CheckInDate;
                model.CheckOutDate = reservation.CheckOutDate;
                model.PaymentMethod = reservation.PaymentMethod;
                model.Email = reservation.Email;
                model.PhoneNumber = reservation.PhoneNumber;
            }

            model.ReservationPackages = reservationPackagesService.GetAllReservationPackages();
            TempData["SuccessMessage"] = "Your reservation is confirmed! Thank You for Booking With Us!";
            return PartialView("_Action", model);
        }

        [HttpPost]
        public JsonResult Action(ReservationActionModel model)
        {
            JsonResult json = new JsonResult();

            bool result = false;
            Reservation reservation = null; // Declare reservation here

            if (model.ID > 0)
            {
                // Retrieve and update the existing reservation
                reservation = reservationsService.GetReservationByID(model.ID);

                reservation.ReservationPackageID = model.ReservationPackageID;
                reservation.Name = model.Name;
                reservation.Description = model.Description;
                reservation.CheckInDate = model.CheckInDate;
                reservation.CheckOutDate = model.CheckOutDate;
                reservation.ReservationNumber = model.ReservationNumber;
                reservation.RoomNumber = model.RoomNumber;
                reservation.Account = model.Account;
                reservation.LengthOfStay = model.LengthOfStay;
                reservation.FeePerNight = model.FeePerNight;
                reservation.TotalAmount = model.TotalAmount;
                reservation.Adults = model.Adults;
                reservation.Children = model.Children;
                reservation.Source = model.Source;
                reservation.ReservationStatus = model.ReservationStatus;
                reservation.PaymentMethod = model.PaymentMethod;
                reservation.Email = model.Email;
                reservation.PhoneNumber = model.PhoneNumber;

                result = reservationsService.UpdateReservation(reservation);
            }
            else
            {
                // Create a new reservation
                reservation = new Reservation
                {
                    ReservationPackageID = model.ReservationPackageID,
                    Name = model.Name,
                    Description = model.Description,
                    CheckInDate = model.CheckInDate,
                    CheckOutDate = model.CheckOutDate,
                    ReservationNumber = model.ReservationNumber,
                    RoomNumber = model.RoomNumber,
                    Account = model.Account,
                    LengthOfStay = model.LengthOfStay,
                    FeePerNight = model.FeePerNight,
                    TotalAmount = model.TotalAmount,
                    Adults = model.Adults,
                    Children = model.Children,
                    Source = model.Source,
                    ReservationStatus = model.ReservationStatus,
                    PaymentMethod = model.PaymentMethod,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber
                };

                result = reservationsService.SaveReservation(reservation);
            }

            if (result)
            {
                TempData["SuccessMessage"] = "Your reservation is confirmed! Thank You for Booking With Us!";
                SendReservationConfirmationEmail(reservation); // Call the email sending method here
                json.Data = new { Success = true };
            }
            else
            {
                json.Data = new { Success = false, Message = "Unable to perform action on Reservations." };
            }

            return json;
        }


        [HttpGet]
        public ActionResult Delete(int ID)
        {
            ReservationActionModel model = new ReservationActionModel();

            var reservation = reservationsService.GetReservationByID(ID);

            model.ID = reservation.ID;

            return PartialView("_Delete", model);
        }

        [HttpPost]
        public JsonResult Delete(ReservationActionModel model)
        {
            JsonResult json = new JsonResult();

            var result = false;

            var reservation = reservationsService.GetReservationByID(model.ID);

            result = reservationsService.DeleteReservation(reservation);

            if (result)
            {   
                json.Data = new { Success = true };
            }
            else
            {
                json.Data = new { Success = false, Message = "Unable to perform action on Reservations." };
            }

            return json;
        }

        public ActionResult CheckOut(int id)
        {
            try
            {
                using (var context = new PMSContext())
                {
                    // Retrieve the reservation by ID
                    var reservation = context.Reservations.FirstOrDefault(r => r.ID == id);
                    if (reservation == null)
                    {
                        return HttpNotFound("Reservation not found.");
                    }

                    // Update reservation status to Checked-Out
                    reservation.ReservationStatus = "Checked-Out";
                    reservation.CheckOutDate = DateTime.UtcNow;

                    // Save changes to the database
                    context.SaveChanges();

                    // Optionally redirect back to the list with a success message
                    TempData["SuccessMessage"] = $"{reservation.Name} has been checked out successfully.";
                    return new HttpStatusCodeResult(200);
                }
            }
            catch (Exception ex)
            {
                // Log error and return error message
                Console.WriteLine($"Error during check-out: {ex.Message}");
                TempData["ErrorMessage"] = "An error occurred while processing the check-out.";
                return RedirectToAction("Index");
            }
        }

        // Inside the PrintInvoice method
        public ActionResult PrintInvoice(int id)
        {
            using (var context = new PMSContext())
            {
                var reservation = context.Reservations
                    .Include("ReservationPackage") // Use string overload to include related data
                    .FirstOrDefault(r => r.ID == id);

                if (reservation == null)
                {
                    return HttpNotFound();
                }

                return View(reservation);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            HttpContext.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Index", "Home", new { area = "" });

        }      

    }
}