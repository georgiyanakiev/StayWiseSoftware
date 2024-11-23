using PMS.Areas.Dashboard.ViewModels;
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
                    model.Name = reservation.GuestName;
                    model.Date = reservation.Date;
                    model.ReservationDetails = reservation.ReservationDetails;
                }
            }

            model.ReservationType = _reservationTypesService.GetAllReservationTypes();
            return PartialView("_Action", model);
        }

        [HttpPost]
        public JsonResult Action(ReservationsViewModels model)
        {
            JsonResult json = new JsonResult();
            var result = false;

            if (model.ReservationId > 0) // Editing an existing reservation
            {
                var reservation = _reservationsService.GetReservationByID(model.ReservationId);
                if (reservation != null)
                {
                    reservation.ReservationId = model.ReservationId;
                    reservation.Name = model.Name;
                    reservation.Date = model.Date;
                    reservation.ReservationDetails = model.ReservationDetails;

                    result = _reservationsService.UpdateReservation(reservation);
                }
            }
            else // Creating a new reservation
            {
                var reservation = new Reservation
                {
                    ReservationId = model.ReservationId,
                    Name = model.Name,
                    Date = model.Date,
                    ReservationDetails = model.ReservationDetails
                };

                result = _reservationsService.SaveReservation(reservation);
            }

            json.Data = new { Success = result };
            return json;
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
