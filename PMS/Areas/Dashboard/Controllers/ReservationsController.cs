using Microsoft.AspNetCore.Mvc;
using PMS.Areas.Dashboard.ViewModels;
using PMS.Areas.Dashboard.ViewModels.ReservationsViewModels;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace PMS.Areas.Dashboard.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly ReservationsService _reservationsService = new ReservationsService();
        private readonly ReservationTypesService _reservationTypesService = new ReservationTypesService();

        public ActionResult Index(string searchTerm, int? reservationTypeID, int? page)
        {
            int recordSize = 10; // Adjust record size per your requirement
            page = page ?? 1;

            var model = new ReservationsViewModels
            {
                SearchTerm = searchTerm,
                ReservationPackageID = reservationTypeID ?? 0,
                Reservations = (List<Reservation>)_reservationsService.SearchReservations(searchTerm, reservationTypeID, page.Value, recordSize),
                ReservationType = _reservationTypesService.GetAllReservationTypes()
            };

            var totalRecords = _reservationsService.SearchReservationCount(searchTerm, reservationTypeID);
            model.Pager = new Pager(totalRecords, page, recordSize);

            return View(model);
        }

        [HttpGet]
        public ActionResult Action(int? ID)
        {
            var model = new ReservationsViewModels();

            if (ID.HasValue) // Editing an existing reservation
            {
                var reservation = _reservationsService.GetReservationByID(ID.Value);
                if (reservation != null)
                {
                    model.ReservationId = reservation.ReservationId;
                    model.ReservationType = reservation.ReservationTypeID;
                    model.Name = reservation.Name;
                    model.Account = reservation.Account;
                    model.GroupName = reservation.GroupName;
                    model.Market = reservation.Market;
                    model.Source = reservation.Source;
                    model.Date = reservation.FirstArrivalDate;
                    model.LengthofStay = reservation.LengthOfStay;
                    model.ReservationTypeID = reservation.RoomTypeID;
                    model.SelectedPackageId = reservation.PackageId; // Ensure this is mapped from your entity

                    // Fetch RoomTypes and Packages using services
                    model.ReservationType = _reservationTypesService.GetAllReservationTypes();
                    model.ReservationPackages = _reservationTypesService.GetAllPackages();
                }
            }
            else
            {
                // Initialize RoomTypes and Packages for new reservations
                model.ReservationType = _reservationTypesService.GetAllReservationTypes();
                model.ReservationPackages = _reservationTypesService.GetAllPackages();
            }

            return PartialView("_Action", model);
        }

        [HttpPost]
        public ActionResult Action(ReservationsViewModels model)
        {
            try
            {
                // Log ModelState errors to help diagnose validation issues
                if (!ModelState.IsValid)
                {
                    // Output errors to help debug the form submission issues
                    var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return Json(new { Success = false, Message = $"Invalid form data: {errors}" });
                }

                // Logic for saving or updating the reservation
                var reservation = new Reservation
                {
                    ReservationId = model.ReservationId,
                    ReservationNumber = model.ReservationNumber,
                    Name = model.Name,
                    Account = model.Account,
                    GroupName = model.GroupName,
                    Market = model.Market,
                    Source = model.Source,
                    Date = model.Date,
                    LengthofStay = model.LengthofStay,
                    ReservationTypeID = model.RoomTypeID,
                    SelectedPackageId = model.SelectedPackageId,
                    ReservationDetails = model.ReservationDetails,
                    Status = model.Status
                };

                if (model.ReservationId > 0)
                {
                    // Update the reservation
                    _reservationsService.UpdateReservation(reservation);
                }
                else
                {
                    // Create new reservation
                    _reservationsService.SaveReservation(reservation);
                }

                return Json(new { Success = true });
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = $"Error: {ex.Message}" });
            }
        }


        [HttpGet]
        public ActionResult Delete(int ID)
        {
            var model = new ReservationsViewModels();
            var reservation = _reservationsService.GetReservationByID(ID);

            if (reservation != null)
            {
                model.ReservationId = reservation.ReservationId;
                model.Name = reservation.Name;
            }

            return PartialView("_Delete", model);
        }

        [HttpPost]
        public JsonResult Delete(ReservationsViewModels model)
        {
            JsonResult json = new JsonResult();
            var result = false;

            var reservation = _reservationsService.GetReservationByID(model.ReservationId);
            if (reservation != null)
            {
                result = _reservationsService.DeleteReservation(reservation);
            }

            json.Data = new { Success = result };
            return json;
        }
    }
}
