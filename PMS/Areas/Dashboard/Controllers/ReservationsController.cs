using System;
using PMS.Data;
using System.IO;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Data.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Web.Configuration;
using Microsoft.AspNet.Identity;
using System.Collections.Generic;
using PMS.Areas.Dashboard.ViewModels;

namespace PMS.Areas.Dashboard.Controllers
{
    public class ReservationsController : Controller
    {
        ReservationPackagesService reservationPackagesService = new ReservationPackagesService();
        ReservationsService reservationsService = new ReservationsService();
        AccommodationsService accommodationsService = new AccommodationsService();
        AccommodationTypesService accommodationsTypeService = new AccommodationTypesService();
        AccommodationPackagesService accommodationsPackageService = new AccommodationPackagesService();

        private void SendReservationConfirmationEmail(Reservation reservation)
        {
            var message = new System.Net.Mail.MailMessage();
            message.From = new System.Net.Mail.MailAddress("StayWiseSoftware@gmail.com");
            message.To.Add(new System.Net.Mail.MailAddress(reservation.Email));
            message.Subject = "Reservation Confirmation - Your Stay with Us";
            message.Body = $@"
                               <!DOCTYPE html>
                               <html>
                               <head>
                                   <style>
                                       body {{
                                           font-family: Arial, sans-serif;
                                           background-color: #f4f4f4;
                                           margin: 0;
                                           padding: 20px;
                                       }}
                                       .container {{
                                           max-width: 600px;
                                           background: #ffffff;
                                           padding: 20px;
                                           border-radius: 10px;
                                           box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
                                           margin: auto;
                                       }}
                                       .header {{
                                           text-align: center;
                                           background-color: #0073e6;
                                           color: white;
                                           padding: 15px;
                                           border-radius: 10px 10px 0 0;
                                           font-size: 20px;
                                           font-weight: bold;
                                       }}
                                       .content {{
                                           padding: 20px;
                                           font-size: 16px;
                                           color: #333;
                                       }}
                                       .details {{
                                           background-color: #f9f9f9;
                                           padding: 15px;
                                           border-radius: 8px;
                                           margin-top: 15px;
                                       }}
                                       .details p {{
                                           margin: 5px 0;
                                       }}
                                       .footer {{
                                           text-align: center;
                                           font-size: 14px;
                                           color: #777;
                                           margin-top: 20px;
                                       }}
                                   </style>
                               </head>
                               <body>
                                   <div class='container'>
                                       <div class='header'>Reservation Confirmation</div>
                                       <div class='content'>
                                           <p>Dear <strong>{reservation.Name}</strong>,</p>
                                           <p>Thank you for choosing our hotel. We are pleased to confirm your reservation details:</p>
                                           <div class='details'>
                                               <p><strong>Reservation Number:</strong> {reservation.ReservationNumber}</p>
                                               <p><strong>Check-in Date:</strong> {reservation.CheckInDate:MMMM dd, yyyy}</p>
                                               <p><strong>Check-out Date:</strong> {reservation.CheckOutDate:MMMM dd, yyyy}</p>
                                               <p><strong>Phone Number:</strong> {reservation.PhoneNumber}</p>
                                               <p><strong>Email:</strong> {reservation.Email}</p>
                                               <p><strong>Fee Per Night:</strong> BGN {reservation.FeePerNight:0.00}</p>
                                               <p><strong>Length Of Stay:</strong> {reservation.LengthOfStay:0}</p>
                                               <p><strong>Total Amount:</strong> BGN {reservation.TotalAmount:0.00}</p>
                                           </div>
                                           <p>We look forward to welcoming you and ensuring you have a wonderful stay.</p>
                                       </div>
                                       <div class='footer'>
                                           Best regards,<br>
                                           <strong>Your Hotel Team</strong>
                                       </div>
                                   </div>
                               </body>
                               </html>";
            message.IsBodyHtml = true;

            using (var smtpClient = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587))
            {
                smtpClient.EnableSsl = true;
                smtpClient.Credentials = new System.Net.NetworkCredential("StayWiseSoftware@gmail.com", "nsbenjpxhskustte");
                smtpClient.Send(message);
            }
        }


        public ActionResult Index(string searchTerm, int? reservationPackageID, int? page)
        {
            int recordSize = 10;
            page = page ?? 1;

            ReservationViewModels model = new ReservationViewModels();

            model.SearchTerm = searchTerm;
            model.ReservationPackageID = reservationPackageID;
            model.ReservationPackages = reservationPackagesService.GetAllReservationPackages();
            model.Accommodations = accommodationsService.GetAllAccommodations();
            model.AccommodationTypes = accommodationsTypeService.GetAllAccommodationTypes();
            model.AccommodationPackages = accommodationsPackageService.GetAllAccommodationPackages();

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
                model.Adults = (int)reservation.Adults;
                model.Children = (int)reservation.Children;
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
                model.RoomStatus = reservation.RoomStatus;
                model.AccommodationID = reservation.AccommodationID;
                model.AccommodationTypeID = reservation.AccommodationTypeID;
                model.AccommodationPackageID = reservation.AccommodationPackageID;

            }

            model.ReservationPackages = reservationPackagesService.GetAllReservationPackages();
            model.AccommodationTypes = accommodationsTypeService.GetAllAccommodationTypes();
            model.AccommodationPackages = accommodationsPackageService.GetAllAccommodationPackages();
            model.Accommodation = accommodationsService.GetAllAccommodations();

            TempData["SuccessMessage"] = "Your reservation is confirmed! Thank You for Booking With Us!";
            return PartialView("_Action", model);
        }

        private string GenerateReservationNumber()
        {
            return Guid.NewGuid().ToString().Replace("-", "").Substring(0, 10).ToUpper();
        }

        public JsonResult GetRoomAvailability()
        {
            int totalRooms = 100; // Example total rooms
            int availableRooms = 25; // Fetch from database

            return Json(new { totalRooms, availableRooms }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Action(ReservationActionModel model)
        {
            JsonResult json = new JsonResult();

            bool result = false;
            Reservation reservation = null; // Declare reservation here

            // Validate room availability first
            bool canBook = CanBookRoom((int)model.AccommodationTypeID, model.CheckInDate, model.CheckOutDate);
            if (!canBook)
            {
                return Json(new { Success = false, Message = "No available rooms of this type for the selected dates." });
            }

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
                reservation.FeePerNight = model.FeePerNight;
                reservation.LengthOfStay = (reservation.CheckOutDate - reservation.CheckInDate).Days;
                reservation.TotalAmount = reservation.FeePerNight * reservation.LengthOfStay;
                reservation.Adults = model.Adults;
                reservation.Children = model.Children;
                reservation.Source = model.Source;
                reservation.ReservationStatus = model.ReservationStatus;
                reservation.PaymentMethod = model.PaymentMethod;
                reservation.Email = model.Email;
                reservation.PhoneNumber = model.PhoneNumber;
                reservation.RoomStatus = model.RoomStatus;
                reservation.AccommodationID = model.AccommodationID;
                reservation.AccommodationTypeID = model.AccommodationTypeID;
                reservation.AccommodationPackageID = model.AccommodationPackageID;

                result = reservationsService.UpdateReservation(reservation);
            }
            else
            {
                // Create a new reservation
                reservation = new Reservation
                {
                    ReservationNumber = GenerateReservationNumber(),
                    FeePerNight = model.FeePerNight,
                    LengthOfStay = model.LengthOfStay,
                    TotalAmount = model.TotalAmount,
                    ReservationStatus = model.ReservationStatus,
                    ReservationPackageID = model.ReservationPackageID,
                    Name = model.Name,
                    Description = model.Description,
                    CheckInDate = model.CheckInDate,
                    CheckOutDate = model.CheckOutDate,
                    RoomNumber = model.RoomNumber,
                    Account = model.Account,              
                    Adults = model.Adults,
                    Children = model.Children,
                    Source = model.Source,
                    PaymentMethod = model.PaymentMethod,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    RoomStatus = model.RoomStatus,
                    AccommodationID = model.AccommodationID,
                    AccommodationTypeID = model.AccommodationTypeID,
                    AccommodationPackageID = model.AccommodationPackageID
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CheckIn(int id)
        {
            try
            {
                
                using (var context = new PMSContext())
                {
                    var reservation = context.Reservations
                        .FirstOrDefault(r => r.ID == id);

                    if (reservation == null)
                    {
                        TempData["ErrorMessage"] = "Reservation not found or access denied.";
                        return RedirectToAction("Index");
                    }

                    if (reservation.ReservationStatus != "Confirmed")
                    {
                        TempData["ErrorMessage"] = "Only confirmed reservations can be checked in.";
                        return RedirectToAction("Index");
                    }

                    reservation.ReservationStatus = "Checked-In";
                    reservation.CheckInDate = DateTime.UtcNow;

                    context.SaveChanges();

                    TempData["SuccessMessage"] = $"{reservation.Name} has been checked in successfully.";

                    // Redirect to the list/index page (adjust as per your app)
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during check-in: {ex.Message}");
                TempData["ErrorMessage"] = "An error occurred while processing the check-in.";
                return RedirectToAction("Index");
            }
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

        [HttpPost]
        public JsonResult AssignRoom()
        {
            try
            {
                // Read the request body
                using (var reader = new StreamReader(Request.InputStream))
                {
                    var requestBody = reader.ReadToEnd();
                    var model = JsonConvert.DeserializeObject<AssignRoomModel>(requestBody);

                    if (model == null || model.ReservationId <= 0 || model.AccommodationId <= 0)
                    {
                        return Json(new { success = false, message = "Invalid data received." });
                    }

                    using (var context = new PMSContext())
                    {
                        var reservation = context.Reservations.FirstOrDefault(r => r.ID == model.ReservationId);
                        if (reservation != null)
                        {
                            reservation.AccommodationID = model.AccommodationId; // Assign new room
                            context.SaveChanges(); // Save changes to database

                            return Json(new { success = true });
                        }
                        return Json(new { success = false, message = "Reservation not found." });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AssignRoomType()
        {
            try
            {
                // Read the request body
                using (var reader = new StreamReader(Request.InputStream))
                {
                    var requestBody = reader.ReadToEnd();
                    var model = JsonConvert.DeserializeObject<AssignRoomTypeModel>(requestBody);

                    // Validate model data
                    if (model == null || model.ReservationId <= 0 || model.AccommodationTypeId <= 0)
                    {
                        return Json(new { success = false, message = "Invalid data received." });
                    }

                    using (var context = new PMSContext())
                    {
                        // Fetch the reservation entry
                        var reservation = context.Reservations.FirstOrDefault(r => r.ID == model.ReservationId);
                        if (reservation == null)
                        {
                            return Json(new { success = false, message = "Reservation not found." });
                        }

                        // Update the accommodation type
                        reservation.AccommodationTypeID = model.AccommodationTypeId;

                        // Attempt to save changes to the database
                        int affectedRows = context.SaveChanges();
                        if (affectedRows > 0)
                        {
                            return Json(new { success = true });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No changes were made to the reservation." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception details (consider using a logging framework)
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AssignRoomPackage()
        {
            try
            {
                // Read the request body
                using (var reader = new StreamReader(Request.InputStream))
                {
                    var requestBody = reader.ReadToEnd();
                    var model = JsonConvert.DeserializeObject<AssignRoomPackageModel>(requestBody);

                    // Validate model data
                    if (model == null || model.ReservationId <= 0 || model.AccommodationPackageId <= 0)
                    {
                        return Json(new { success = false, message = "Invalid data received." });
                    }

                    using (var context = new PMSContext())
                    {
                        // Fetch the reservation entry
                        var reservation = context.Reservations.FirstOrDefault(r => r.ID == model.ReservationId);
                        if (reservation == null)
                        {
                            return Json(new { success = false, message = "Reservation not found." });
                        }

                        // Update the accommodation Package
                        reservation.AccommodationPackageID = model.AccommodationPackageId;

                        // Attempt to save changes to the database
                        int affectedRows = context.SaveChanges();
                        if (affectedRows > 0)
                        {
                            return Json(new { success = true });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No changes were made to the reservation." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception details (consider using a logging framework)
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AssignReservationPackage()
        {
            try
            {
                // Read the request body
                using (var reader = new StreamReader(Request.InputStream))
                {
                    var requestBody = reader.ReadToEnd();
                    var model = JsonConvert.DeserializeObject<AssignReservationPackageModel>(requestBody);

                    // Validate model data
                    if (model == null || model.ReservationId <= 0 || model.ReservationPackageId <= 0)
                    {
                        return Json(new { success = false, message = "Invalid data received." });
                    }

                    using (var context = new PMSContext())
                    {
                        // Fetch the reservation entry
                        var reservation = context.Reservations.FirstOrDefault(r => r.ID == model.ReservationId);
                        if (reservation == null)
                        {
                            return Json(new { success = false, message = "Reservation not found." });
                        }

                        // Update the Reservation Package
                        reservation.ReservationPackageID = model.ReservationPackageId;

                        // Attempt to save changes to the database
                        int affectedRows = context.SaveChanges();
                        if (affectedRows > 0)
                        {
                            return Json(new { success = true });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No changes were made to the reservation." });
                        }
                    }
                }
            }
            catch (JsonException jsonEx)
            {
                // Handle JSON deserialization errors
                return Json(new { success = false, message = "Invalid JSON format: " + jsonEx.Message });
            }
            catch (Exception ex)
            {
                // Log the exception details (consider using a logging framework)
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        private bool CanBookRoom(int roomTypeId, DateTime? checkIn, DateTime? checkOut)
        {
            if (!checkIn.HasValue || !checkOut.HasValue)
                return false;

            using (var context = new PMSContext())
            {
                // Get all rooms of this type
                var allRoomsOfType = context.Accommodations
                                            .Where(a => a.AccommodationTypeID == roomTypeId)
                                            .Select(a => a.ID)
                                            .ToList();

                if (!allRoomsOfType.Any())
                    return false; // no rooms of this type at all

                // Find rooms booked/checked-in overlapping the date range
                var bookedRooms = context.Reservations
                    .Where(r => allRoomsOfType.Contains((int)r.AccommodationID) &&
                                (r.ReservationStatus == "Confirmed" || r.ReservationStatus == "Checked-In") &&
                                r.CheckInDate < checkOut.Value &&
                                r.CheckOutDate > checkIn.Value)
                    .Select(r => r.AccommodationID)
                    .Distinct()
                    .ToList();

                int availableRoomsCount = allRoomsOfType.Count - bookedRooms.Count;

                return availableRoomsCount > 0;
            }
        }
    }
}